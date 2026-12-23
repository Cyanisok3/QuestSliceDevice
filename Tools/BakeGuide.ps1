# Bake only the display glyphs used in the guide, independent of Android system fonts.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$dir=Join-Path $PSScriptRoot '..\Assets\SliceLab'
$src=Get-Content -Encoding UTF8 -LiteralPath "$dir\ExperimentGuide.cs","$dir\CardSliceController.Guide.cs","$dir\CardSliceController.cs","$dir\GuidePanel.cs","$dir\PenScale.cs" -Raw
$src+=Get-Content -Encoding UTF8 -LiteralPath "$dir\SectionPanel.cs","$dir\CardSliceController.Study.cs" -Raw
$chars='ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789.,:-+/?()'
foreach($ch in ($src -join '').ToCharArray()){
    if([int]$ch -gt 127 -and !$chars.Contains([string]$ch)){$chars+=$ch}
}
if($chars.Length -gt 575){throw "Glyph sheet is full ($($chars.Length))"}
$bmp=[Drawing.Bitmap]::new(2304,2304)
$g=[Drawing.Graphics]::FromImage($bmp)
$font=[Drawing.Font]::new("Microsoft YaHei UI",74,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel)
$fmt=[Drawing.StringFormat]::new()
$fmt.Alignment='Center';$fmt.LineAlignment='Center';$fmt.FormatFlags='NoWrap,NoClip'
try {
    $g.Clear([Drawing.Color]::Black)
    $g.TextRenderingHint='AntiAliasGridFit'
    $g.FillRectangle([Drawing.Brushes]::White,0,0,96,96)
    for($i=1;$i -le $chars.Length;$i++){
        $x=($i%24)*96; $y=[int][math]::Floor($i/24)*96
        $box=[Drawing.RectangleF]::new($x,$y,96,96)
        $g.DrawString([string]$chars[$i-1],$font,[Drawing.Brushes]::White,$box,$fmt)
    }
    $bmp.Save("$dir\Resources\GuideGlyphs.bytes",[Drawing.Imaging.ImageFormat]::Png)
    [IO.File]::WriteAllText("$dir\Resources\GuideChars.txt",$chars,[Text.UTF8Encoding]::new($false))
    "Guide glyph count $($chars.Length)"
}finally{$g.Dispose();$bmp.Dispose();$font.Dispose();$fmt.Dispose()}
