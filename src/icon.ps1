# Compile the original idle sprite into a Windows icon directory.
$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing
$atlas=[Drawing.Bitmap]::new((Join-Path $PSScriptRoot "atlas.png"))
$sizes=16,20,24,32,40,48,64,96,128,256
$stream=[IO.MemoryStream]::new()
$writer=[IO.BinaryWriter]::new($stream)
$writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$sizes.Count)
$offset=6+16*$sizes.Count
foreach($size in $sizes){
 $stream.Position=$offset
 $img=[Drawing.Bitmap]::new($size,$size)
 $graphics=[Drawing.Graphics]::FromImage($img)
 $graphics.PixelOffsetMode=[Drawing.Drawing2D.PixelOffsetMode]::Half
 $graphics.InterpolationMode=if($size -gt 128){[Drawing.Drawing2D.InterpolationMode]::NearestNeighbor}else{[Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic}
 $graphics.DrawImage($atlas,[Drawing.Rectangle]::new(0,0,$size,$size),196,14,184,184,[Drawing.GraphicsUnit]::Pixel)
 if($size -eq 256){
  $png=[IO.MemoryStream]::new()
  $img.Save($png,[Drawing.Imaging.ImageFormat]::Png)
  $writer.Write($png.ToArray())
  $png.Dispose();$graphics.Dispose();$img.Dispose()
 }else{
 $stride=[int]([math]::Ceiling($size/32)*4)
 $mask=[byte[]]::new($size*$stride)
 foreach($value in @(40,$size,($size*2),2097153,0,($size*$size*4),0,0,0,0)){$writer.Write([int]$value)}
 for($y=$size-1;$y -ge 0;$y--){
  for($x=0;$x -lt $size;$x++){
   $pixel=$img.GetPixel($x,$y)
   $writer.Write($pixel.ToArgb())
   if(!$pixel.A){$index=($size-1-$y)*$stride+($x -shr 3);$mask[$index]=$mask[$index] -bor (128 -shr ($x%8))}
  }
 }
 $writer.Write($mask);$graphics.Dispose();$img.Dispose()
 }
 $end=$stream.Position
 $stream.Position=6+16*[array]::IndexOf($sizes,$size)
 $writer.Write([byte]($size%256));$writer.Write([byte]($size%256));$writer.Write([uint16]0)
 $writer.Write([uint16]1);$writer.Write([uint16]32);$writer.Write([int]($end-$offset));$writer.Write([int]$offset)
 $offset=$end
}
[IO.File]::WriteAllBytes((Join-Path $PSScriptRoot 'cat.ico'),$stream.ToArray())
$writer.Dispose()

$atlas.Dispose()
