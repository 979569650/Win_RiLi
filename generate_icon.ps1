Add-Type -AssemblyName System.Drawing

$size = 256
$bitmap = New-Object System.Drawing.Bitmap $size, $size
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias

# Colors
$redColor = [System.Drawing.Color]::FromArgb(255, 230, 50, 50)
$whiteColor = [System.Drawing.Color]::White
$grayColor = [System.Drawing.Color]::FromArgb(255, 240, 240, 240)
$textColor = [System.Drawing.Color]::Black

# Clear transparent
$graphics.Clear([System.Drawing.Color]::Transparent)

# Draw Shadow (Offset rounded rect)
$rect = New-Object System.Drawing.Rectangle 20, 20, 216, 216
$path = New-Object System.Drawing.Drawing2D.GraphicsPath
$radius = 40
$path.AddArc($rect.X, $rect.Y, $radius, $radius, 180, 90)
$path.AddArc($rect.Right - $radius, $rect.Y, $radius, $radius, 270, 90)
$path.AddArc($rect.Right - $radius, $rect.Bottom - $radius, $radius, $radius, 0, 90)
$path.AddArc($rect.X, $rect.Bottom - $radius, $radius, $radius, 90, 90)
$path.CloseFigure()

# Main Body (White)
$whiteBrush = New-Object System.Drawing.SolidBrush $whiteColor
$graphics.FillPath($whiteBrush, $path)

# Header (Red)
# Create a path for the top part
$headerRect = New-Object System.Drawing.Rectangle 20, 20, 216, 70
$headerPath = New-Object System.Drawing.Drawing2D.GraphicsPath
$headerPath.AddArc($rect.X, $rect.Y, $radius, $radius, 180, 90)
$headerPath.AddArc($rect.Right - $radius, $rect.Y, $radius, $radius, 270, 90)
$headerPath.AddLine($rect.Right, $rect.Y + $radius, $rect.Right, $rect.Y + 70)
$headerPath.AddLine($rect.Right, $rect.Y + 70, $rect.X, $rect.Y + 70)
$headerPath.AddLine($rect.X, $rect.Y + 70, $rect.X, $rect.Y + $radius)
$headerPath.CloseFigure()

$redBrush = New-Object System.Drawing.SolidBrush $redColor
$graphics.FillPath($redBrush, $headerPath)

# Draw "Ri" text
$fontSize = 100
$fontFamily = New-Object System.Drawing.FontFamily "Arial"
$fontStyle = [System.Drawing.FontStyle]::Bold
$unit = [System.Drawing.GraphicsUnit]::Pixel
$font = New-Object System.Drawing.Font $fontFamily, $fontSize, $fontStyle, $unit

$format = New-Object System.Drawing.StringFormat
$format.Alignment = [System.Drawing.StringAlignment]::Center
$format.LineAlignment = [System.Drawing.StringAlignment]::Center

$textBrush = New-Object System.Drawing.SolidBrush $textColor
# Center the text in the body area (below header)
$bodyRect = New-Object System.Drawing.RectangleF 20, 90, 216, 146
$graphics.DrawString("20", $font, $textBrush, $bodyRect, $format)

# Draw small circles (binding holes) at top
$holeBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 200, 200, 200))
$holeY = 40
$holeX1 = 70
$holeX2 = 186
$graphics.FillEllipse($holeBrush, $holeX1, $holeY, 20, 20)
$graphics.FillEllipse($holeBrush, $holeX2, $holeY, 20, 20)

# Save as Icon
$iconHandle = $bitmap.GetHicon()
$icon = [System.Drawing.Icon]::FromHandle($iconHandle)
$outputPath = Join-Path (Get-Location) "src\RiLi.App\app.ico"
$fileMode = [System.IO.FileMode]::Create
$fileStream = New-Object System.IO.FileStream $outputPath, $fileMode
$icon.Save($fileStream)
$fileStream.Close()

# Cleanup
$graphics.Dispose()
$bitmap.Dispose()
$icon.Dispose()
$whiteBrush.Dispose()
$redBrush.Dispose()
$textBrush.Dispose()
$holeBrush.Dispose()
$font.Dispose()
Write-Host "Icon generated successfully at $outputPath"
