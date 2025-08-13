# Flipkart Automation with Playwright & .NET 9

A robust web automation tool built with .NET 9 and Microsoft Playwright that automates browsing Flipkart.com, performs product searches, captures screenshots, and records video of the entire session.

## Features

- 🌐 **Headless Browser Automation**: Runs Chromium in headless mode for efficient automation
- 🔍 **Smart Search**: Automatically searches for products on Flipkart
- 📸 **Screenshot Capture**: Takes full-page screenshots at regular intervals during scrolling
- 🎥 **Video Recording**: Records the entire browsing session as a WebM video
- 📜 **Intelligent Scrolling**: Handles lazy-loaded content with smart scroll detection
- 🚫 **Popup Handling**: Automatically detects and closes login popups
- ⏱️ **Network Idle Detection**: Waits for content to load before capturing screenshots
- 📊 **Progress Tracking**: Provides detailed console output for monitoring automation progress

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Windows, macOS, or Linux operating system
- Internet connection for accessing Flipkart.com

## Installation

1. Clone the repository:
```bash
git clone https://github.com/yourusername/flipkart-automation.git
cd flipkart-automation
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

4. Install Playwright browsers:
```powershell
# Windows PowerShell
powershell -ExecutionPolicy Bypass -File InstallPlaywright.ps1

# Or manually
cd bin/Debug/net9.0
./playwright.ps1 install chromium
```

## Usage

Run the application:
```bash
dotnet run
```

The application will:
1. Launch Chromium browser in headless mode
2. Navigate to Flipkart.com
3. Handle any login popups
4. Search for "mobile" products
5. Scroll through search results
6. Capture screenshots during scrolling
7. Save video recording of the session
8. Exit gracefully

## Output

The application creates two directories:

### Screenshots Directory
- Location: `./Screenshots/`
- Contains numbered screenshots (screenshot1.png, screenshot2.png, etc.)
- Includes a final full-page screenshot (screenshot_final.png)
- Full-page captures showing the entire scrollable content

### Videos Directory
- Location: `./Videos/`
- Contains WebM video files with timestamp (e.g., `flipkart_session_20250813_154356.webm`)
- Full HD recording (1920x1080) of the entire session

## Configuration

Key parameters in `Program.cs`:

```csharp
const int maxScrolls = 10;        // Maximum number of scroll iterations
const int scrollDelay = 2000;     // Delay between scrolls (milliseconds)
ViewportSize = new ViewportSize { Width = 1920, Height = 1080 }  // Browser viewport size
```

## Console Output Example

```
Starting Flipkart automation...
Created Screenshots directory: C:\FlipkartAutomation\Screenshots
Created Videos directory: C:\FlipkartAutomation\Videos
Launching Chromium browser in headless mode...
Navigating to https://www.flipkart.com...
Successfully loaded Flipkart homepage
Checking for login popup...
No login popup found
Searching for 'mobile'...
Typed 'mobile' in search bar
Search initiated, waiting for results...
Search results loaded
Starting to scroll through results and capture screenshots...
Screenshot 1 saved: C:\FlipkartAutomation\Screenshots\screenshot1.png
Scroll 1/10...
Screenshot 2 saved: C:\FlipkartAutomation\Screenshots\screenshot2.png
Scroll progress: 10%
...
Scrolling completed. Total screenshots taken: 10
Automation completed successfully!
Video saved: C:\FlipkartAutomation\Videos\flipkart_session_20250813_154356.webm
Browser closed gracefully
```

## Project Structure

```
FlipkartAutomation/
├── Program.cs              # Main application code
├── FlipkartAutomation.csproj  # Project configuration
├── InstallPlaywright.ps1   # Playwright installation script
├── README.md              # This file
├── Screenshots/           # Generated screenshots (created at runtime)
└── Videos/               # Recorded videos (created at runtime)
```

## Technologies Used

- **C# / .NET 9**: Modern, cross-platform framework
- **Microsoft.Playwright**: Powerful browser automation library
- **Async/Await**: Efficient asynchronous programming
- **LINQ**: Data querying and manipulation

## Error Handling

The application includes comprehensive error handling for:
- Network timeouts
- Missing elements
- File system operations
- Video recording issues
- Browser launch failures

## Best Practices Implemented

- ✅ Async/await throughout for non-blocking operations
- ✅ Proper resource disposal with `using` statements
- ✅ Network idle state checking before screenshots
- ✅ Graceful error handling and logging
- ✅ Clean separation of concerns with dedicated methods
- ✅ Configurable parameters for easy customization

## Troubleshooting

### Playwright browsers not installed
Run the installation script:
```powershell
powershell -ExecutionPolicy Bypass -File InstallPlaywright.ps1
```

### Access denied errors
Ensure you have write permissions to the application directory

### Network timeouts
- Check your internet connection
- Increase timeout values in the code if needed

### Video file issues
The application automatically handles video file naming conflicts by appending timestamps

## Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Disclaimer

This tool is for educational and testing purposes only. Please respect Flipkart's Terms of Service and robots.txt when using this automation tool. Consider implementing rate limiting and respectful crawling practices in production use.

## Author

Created with Microsoft Playwright and .NET 9

## Support

For issues, questions, or suggestions, please open an issue in the GitHub repository.