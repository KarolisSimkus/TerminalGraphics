using System.Text;

Console.OutputEncoding = Encoding.UTF8;   // so █ prints correctly
Console.Write("\u001b[?25l");             // hide cursor

int scale = 2;
int width = 20 * scale;
int height = 10 * scale;
const string ESC = "\u001b";

double angle = 0.0;
var sb = new StringBuilder();

while (true)
{
    double step = 2 * Math.PI / 3;

    double x1 = Math.Cos(angle + step * 0) * width * 0.5 + width * 0.5;
    double y1 = Math.Sin(angle + step * 0) * height * 0.5 + height * 0.5;
    double x2 = Math.Cos(angle + step * 1) * width * 0.5 + width * 0.5;
    double y2 = Math.Sin(angle + step * 1) * height * 0.5 + height * 0.5;
    double x3 = Math.Cos(angle + step * 2) * width * 0.5 + width * 0.5;
    double y3 = Math.Sin(angle + step * 2) * height * 0.5 + height * 0.5;

    int r1 = 255, g1 = 0, b1 = 0;
    int r2 = 0, g2 = 255, b2 = 0;
    int r3 = 0, g3 = 0, b3 = 255;

    double detA = (x1 - x3) * (y2 - y3) - (x2 - x3) * (y1 - y3);

    sb.Clear();
    for (int y = 0; y < height; ++y)
    {
        for (int x = 0; x < width; ++x)
        {
            double u1 = ((y2 - y3) * (x - x3) - (x2 - x3) * (y - y3)) / detA;
            double u2 = ((x1 - x3) * (y - y3) - (y1 - y3) * (x - x3)) / detA;
            double u3 = 1 - u1 - u2;

            if (u1 < 0 || u2 < 0 || u3 < 0)
            {
                sb.Append(' ');
                continue;
            }

            int r = (int)(u1 * r1 + u2 * r2 + u3 * r3);
            int g = (int)(u1 * g1 + u2 * g2 + u3 * g3);
            int b = (int)(u1 * b1 + u2 * b2 + u3 * b3);
            sb.Append($"{ESC}[38;2;{r};{g};{b}m█");
        }
        sb.Append($"{ESC}[0m\n");
    }
    sb.Append($"{ESC}[{height}A\r");      // move cursor back to top-left

    Console.Write(sb.ToString());

    angle += 0.01;
    Thread.Sleep(16);
}