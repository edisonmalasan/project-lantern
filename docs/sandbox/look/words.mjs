// Writes words on a finished picture. They are the only thing plain Node cannot draw, so Windows itself does it. No browser.
import { execFileSync } from 'node:child_process';
/** words: [x, y, text, size, colour, centred], in pixels. */
export function write(from, to, words) {
  const lines = words.map(([x, y, text, size = 15, colour = '#a9b6bc', centred]) => `W ${x} ${y} '${text.replaceAll("'", "''")}' ${size} '${colour}' $${!!centred}`);
  execFileSync('powershell', ['-NoProfile', '-Command', `Add-Type -AssemblyName System.Drawing; $p = New-Object System.Drawing.Bitmap '${from}'; $g = [System.Drawing.Graphics]::FromImage($p); $g.TextRenderingHint = 'AntiAlias'; function W($x, $y, $t, $s, $c, $m) { $f = New-Object System.Drawing.Font 'Segoe UI', $s, ([System.Drawing.FontStyle]::Regular), ([System.Drawing.GraphicsUnit]::Pixel); $b = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($c)); if ($m) { $x -= $g.MeasureString($t, $f).Width / 2 }; $g.DrawString($t, $f, $b, $x, $y) }; ${lines.join('; ')}; $p.Save('${to}', [System.Drawing.Imaging.ImageFormat]::Png)`], { stdio: 'inherit' });
}
