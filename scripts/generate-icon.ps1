Add-Type -AssemblyName System.Drawing

$assetDir = Join-Path (Split-Path -Parent $PSScriptRoot) 'Assets'
New-Item -ItemType Directory -Path $assetDir -Force | Out-Null

$pngPath = Join-Path $assetDir 'icon.png'
$icoPath = Join-Path $assetDir 'app.ico'
$size = 256

$bitmap = [System.Drawing.Bitmap]::new($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([System.Drawing.Color]::Transparent)

$shadowBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(55, 0, 0, 0))
$graphics.FillEllipse($shadowBrush, 18, 22, 220, 220)
$shadowBrush.Dispose()

$whiteBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::White)
$graphics.FillEllipse($whiteBrush, 14, 10, 228, 228)
$whiteBrush.Dispose()

$borderPen = [System.Drawing.Pen]::new([System.Drawing.Color]::FromArgb(220, 230, 235, 245), 4)
$graphics.DrawEllipse($borderPen, 16, 12, 224, 224)
$borderPen.Dispose()

$accentBounds = [System.Drawing.Rectangle]::new(58, 58, 140, 140)
$accentBrush = [System.Drawing.Drawing2D.LinearGradientBrush]::new(
    $accentBounds,
    [System.Drawing.Color]::FromArgb(0, 105, 255),
    [System.Drawing.Color]::FromArgb(32, 156, 255),
    [System.Drawing.Drawing2D.LinearGradientMode]::ForwardDiagonal)
$graphics.FillEllipse($accentBrush, 56, 54, 144, 144)
$accentBrush.Dispose()

$cursorPath = [System.Drawing.Drawing2D.GraphicsPath]::new()
$cursorPath.AddPolygon([System.Drawing.PointF[]]@(
    [System.Drawing.PointF]::new(92, 75),
    [System.Drawing.PointF]::new(164, 143),
    [System.Drawing.PointF]::new(133, 148),
    [System.Drawing.PointF]::new(151, 190),
    [System.Drawing.PointF]::new(131, 198),
    [System.Drawing.PointF]::new(113, 155),
    [System.Drawing.PointF]::new(90, 178)
))

$matrix = [System.Drawing.Drawing2D.Matrix]::new()
$matrix.Translate(5, 7)
$cursorPath.Transform($matrix)
$cursorShadow = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(70, 0, 0, 0))
$graphics.FillPath($cursorShadow, $cursorPath)
$cursorShadow.Dispose()
$matrix.Reset()
$matrix.Translate(-5, -7)
$cursorPath.Transform($matrix)
$matrix.Dispose()

$cursorBrush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::White)
$cursorPen = [System.Drawing.Pen]::new([System.Drawing.Color]::FromArgb(210, 245, 248, 255), 3)
$graphics.FillPath($cursorBrush, $cursorPath)
$graphics.DrawPath($cursorPen, $cursorPath)
$cursorBrush.Dispose()
$cursorPen.Dispose()
$cursorPath.Dispose()

$rayPen = [System.Drawing.Pen]::new([System.Drawing.Color]::White, 8)
$rayPen.StartCap = [System.Drawing.Drawing2D.LineCap]::Round
$rayPen.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawLine($rayPen, 77, 95, 54, 83)
$graphics.DrawLine($rayPen, 83, 76, 72, 52)
$graphics.DrawLine($rayPen, 103, 67, 111, 42)
$graphics.DrawLine($rayPen, 68, 119, 43, 121)
$rayPen.Dispose()

$graphics.Dispose()
$bitmap.Save($pngPath, [System.Drawing.Imaging.ImageFormat]::Png)
$bitmap.Dispose()

$pngBytes = [IO.File]::ReadAllBytes($pngPath)
$icoBytes = [byte[]]::new(22 + $pngBytes.Length)
$icoBytes[0] = 0
$icoBytes[1] = 0
$icoBytes[2] = 1
$icoBytes[3] = 0
$icoBytes[4] = 1
$icoBytes[5] = 0
$icoBytes[6] = 0
$icoBytes[7] = 0
$icoBytes[8] = 0
$icoBytes[9] = 0
$icoBytes[10] = 1
$icoBytes[11] = 0
$icoBytes[12] = 32
$icoBytes[13] = 0
[BitConverter]::GetBytes([UInt32]$pngBytes.Length).CopyTo($icoBytes, 14)
[BitConverter]::GetBytes([UInt32]22).CopyTo($icoBytes, 18)
[Array]::Copy($pngBytes, 0, $icoBytes, 22, $pngBytes.Length)
[IO.File]::WriteAllBytes($icoPath, $icoBytes)
