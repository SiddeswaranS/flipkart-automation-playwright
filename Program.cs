using Microsoft.Playwright;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace FlipkartAutomation
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Starting Flipkart automation...");

            // Create directories for screenshots and videos
            var screenshotsDir = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");
            var videosDir = Path.Combine(Directory.GetCurrentDirectory(), "Videos");

            if (!Directory.Exists(screenshotsDir))
            {
                Directory.CreateDirectory(screenshotsDir);
                Console.WriteLine($"Created Screenshots directory: {screenshotsDir}");
            }

            if (!Directory.Exists(videosDir))
            {
                Directory.CreateDirectory(videosDir);
                Console.WriteLine($"Created Videos directory: {videosDir}");
            }

            // Clean up previous screenshots
            foreach (var file in Directory.GetFiles(screenshotsDir, "*.png"))
            {
                File.Delete(file);
            }

            using var playwright = await Playwright.CreateAsync();
            
            Console.WriteLine("Launching Chromium browser in headless mode...");
            
            // Configure browser with video recording
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
                Args = new[] { "--start-maximized" }
            });

            // Create context with video recording
            await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1920, Height = 1080 },
                RecordVideoDir = videosDir,
                RecordVideoSize = new RecordVideoSize { Width = 1920, Height = 1080 }
            });

            var page = await context.NewPageAsync();
            
            try
            {
                // Navigate to Flipkart
                Console.WriteLine("Navigating to https://www.flipkart.com...");
                await page.GotoAsync("https://www.flipkart.com", new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.NetworkIdle,
                    Timeout = 60000
                });
                Console.WriteLine("Successfully loaded Flipkart homepage");

                // Handle login popup if it appears
                await HandleLoginPopup(page);

                // Search for "mobile"
                await SearchForMobile(page);

                // Wait for search results to load
                await page.WaitForSelectorAsync("div[data-id]", new PageWaitForSelectorOptions
                {
                    Timeout = 30000
                });
                Console.WriteLine("Search results loaded");

                // Scroll and take screenshots
                await ScrollAndCaptureScreenshots(page, screenshotsDir);

                Console.WriteLine("Automation completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error occurred: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            finally
            {
                // Close the context first to ensure video is saved properly
                await context.CloseAsync();
                
                // Wait a bit for video to be written to disk
                await Task.Delay(2000);
                
                // Find and rename the video file
                try
                {
                    var videoFiles = Directory.GetFiles(videosDir, "*.webm");
                    if (videoFiles.Length > 0)
                    {
                        var latestVideo = videoFiles.OrderByDescending(f => new FileInfo(f).CreationTime).First();
                        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                        var finalVideoPath = Path.Combine(videosDir, $"flipkart_session_{timestamp}.webm");
                        
                        if (!latestVideo.Contains("flipkart_session"))
                        {
                            File.Move(latestVideo, finalVideoPath, true);
                            Console.WriteLine($"Video saved: {finalVideoPath}");
                        }
                        else
                        {
                            Console.WriteLine($"Video saved: {latestVideo}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No video file found in the Videos directory");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing video: {ex.Message}");
                }
                
                Console.WriteLine("Browser closed gracefully");
            }
        }

        static async Task HandleLoginPopup(IPage page)
        {
            try
            {
                Console.WriteLine("Checking for login popup...");
                
                // Wait a bit for popup to appear
                await page.WaitForTimeoutAsync(2000);

                // Try to find and close the login popup
                var closeButton = await page.QuerySelectorAsync("button._2KpZ6l._2doB4z");
                if (closeButton != null)
                {
                    await closeButton.ClickAsync();
                    Console.WriteLine("Login popup closed");
                    await page.WaitForTimeoutAsync(1000);
                }
                else
                {
                    // Alternative selector for close button
                    var alternativeClose = await page.QuerySelectorAsync("button:has-text('✕')");
                    if (alternativeClose != null)
                    {
                        await alternativeClose.ClickAsync();
                        Console.WriteLine("Login popup closed (alternative method)");
                        await page.WaitForTimeoutAsync(1000);
                    }
                    else
                    {
                        Console.WriteLine("No login popup found");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error handling login popup: {ex.Message}");
            }
        }

        static async Task SearchForMobile(IPage page)
        {
            Console.WriteLine("Searching for 'mobile'...");
            
            // Find the search input
            var searchInput = await page.WaitForSelectorAsync("input[type='text'][name='q']", new PageWaitForSelectorOptions
            {
                Timeout = 30000
            });

            if (searchInput != null)
            {
                // Click on the search input to focus
                await searchInput.ClickAsync();
                
                // Clear any existing text
                await searchInput.FillAsync("");
                
                // Type "mobile"
                await searchInput.TypeAsync("mobile", new ElementHandleTypeOptions
                {
                    Delay = 100
                });
                
                Console.WriteLine("Typed 'mobile' in search bar");
                
                // Press Enter to search
                await searchInput.PressAsync("Enter");
                
                Console.WriteLine("Search initiated, waiting for results...");
                
                // Wait for navigation and results to load
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                await page.WaitForTimeoutAsync(3000);
            }
            else
            {
                throw new Exception("Search input not found");
            }
        }

        static async Task ScrollAndCaptureScreenshots(IPage page, string screenshotsDir)
        {
            Console.WriteLine("Starting to scroll through results and capture screenshots...");
            
            int screenshotCount = 1;
            int scrollCount = 0;
            const int maxScrolls = 10;
            const int scrollDelay = 2000;
            
            // Take initial screenshot
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            var initialScreenshotPath = Path.Combine(screenshotsDir, $"screenshot{screenshotCount}.png");
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = initialScreenshotPath,
                FullPage = true
            });
            Console.WriteLine($"Screenshot {screenshotCount} saved: {initialScreenshotPath}");
            screenshotCount++;

            // Get initial scroll height
            var previousHeight = await page.EvaluateAsync<int>("() => document.body.scrollHeight");

            while (scrollCount < maxScrolls)
            {
                scrollCount++;
                Console.WriteLine($"Scroll {scrollCount}/{maxScrolls}...");
                
                // Scroll down
                await page.EvaluateAsync(@"() => {
                    window.scrollBy(0, window.innerHeight);
                }");
                
                // Wait for content to load
                await page.WaitForTimeoutAsync(scrollDelay);
                await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
                {
                    Timeout = 10000
                });

                // Check if we've reached the bottom
                var currentHeight = await page.EvaluateAsync<int>("() => document.body.scrollHeight");
                var scrollPosition = await page.EvaluateAsync<int>("() => window.pageYOffset + window.innerHeight");
                
                // Take screenshot after scroll
                var screenshotPath = Path.Combine(screenshotsDir, $"screenshot{screenshotCount}.png");
                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = screenshotPath,
                    FullPage = true
                });
                Console.WriteLine($"Screenshot {screenshotCount} saved: {screenshotPath}");
                screenshotCount++;

                // Check if we've reached the end
                if (currentHeight == previousHeight && scrollPosition >= currentHeight - 100)
                {
                    Console.WriteLine("Reached the end of the page");
                    
                    // Try to load more content if there's a "Load More" button
                    var loadMoreButton = await page.QuerySelectorAsync("button:has-text('Load More'), div:has-text('Load More')");
                    if (loadMoreButton != null)
                    {
                        try
                        {
                            await loadMoreButton.ClickAsync();
                            Console.WriteLine("Clicked 'Load More' button");
                            await page.WaitForTimeoutAsync(3000);
                            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
                        }
                        catch
                        {
                            Console.WriteLine("Could not click 'Load More' button");
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }

                previousHeight = currentHeight;
                
                // Progress update
                Console.WriteLine($"Scroll progress: {(scrollCount * 100) / maxScrolls}%");
            }

            // Take final full-page screenshot
            var finalScreenshotPath = Path.Combine(screenshotsDir, $"screenshot_final.png");
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = finalScreenshotPath,
                FullPage = true
            });
            Console.WriteLine($"Final screenshot saved: {finalScreenshotPath}");
            
            Console.WriteLine($"Scrolling completed. Total screenshots taken: {screenshotCount}");
        }
    }
}
