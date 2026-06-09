// NuGet: Spectre.Console

using System;
using System.Collections.Generic;
using Spectre.Console;

class PolygonConsole
{
    // Layout constants
    const int LeftPanelWidth  = 38;
    const int Divider         = 40;   // column where drawing area starts
    const int DrawWidth       = 80;   // characters wide for drawing
    const int DrawHeight      = 45;   // character rows tall for drawing
    const int DrawOriginRow   = 2;    // top row of drawing area

    // Character "pixels" for the shape
    const char VertexChar  = '◆';//'X';
    const char EdgeChar    = '·';//'*';
    const char CenterChar  = '+';

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.CursorVisible  = false;
        Console.Clear();

        DrawDivider();
        DrawLabel("POLYGON EXPLORER", 0);

        while (true)
        {
            // --- Left panel: prompt ---
            WriteLeft(3, "[bold yellow]Enter sides (3-20) or 0 to quit:[/]", markup: true);
            Console.SetCursorPosition(2, 4);
            Console.Write(new string(' ', LeftPanelWidth - 2)); // clear old input
            Console.SetCursorPosition(2, 4);
            Console.CursorVisible = true;
            string? input = Console.ReadLine();
            Console.CursorVisible = false;

            if (!int.TryParse(input, out int sides) || sides == 0) break;
            sides = Math.Clamp(sides, 3, 20);

            // --- Left panel: stats ---
            ClearLeftPanel(6, 18);
            double interior = (sides - 2) * 180.0 / sides;
            double exterior = 360.0 / sides;
            int    sumAngles = (sides - 2) * 180;
            string shapeName = GetShapeName(sides);

            WriteLeft(6,  $"Shape      : [cyan]{shapeName}[/]",          markup: true);
            WriteLeft(7,  $"Sides      : [green]{sides}[/]",              markup: true);
            WriteLeft(8,  $"Interior ∠ : [yellow]{interior:F2}°[/]",     markup: true);
            WriteLeft(9,  $"Exterior ∠ : [yellow]{exterior:F2}°[/]",     markup: true);
            WriteLeft(10, $"Angle sum  : [magenta]{sumAngles}°[/]",      markup: true);
            WriteLeft(11, $"Formula    : [dim](n-2)×180 = ({sides}-2)×180[/]", markup: true);

            // --- Right panel: draw shape ---
            ClearDrawArea();
            DrawPolygon(sides);
        }

        Console.SetCursorPosition(0, DrawHeight + DrawOriginRow + 2);
        Console.CursorVisible = true;
        AnsiConsole.MarkupLine("[grey]Goodbye![/]");
    }

    // ── Drawing ────────────────────────────────────────────────────────────

    static void DrawPolygon(int n)
    {
        double cx = DrawWidth  / 2.0;
        double cy = DrawHeight / 2.0;
        // Terminal cells are ~2× taller than wide; scale radius accordingly
        double rx = (DrawWidth  / 2.0) - 3;
        double ry = (DrawHeight / 2.0) - 2;

        // Compute vertices
        var verts = new List<(double x, double y)>();
        for (int i = 0; i < n; i++)
        {
            double angle = -Math.PI / 2 + 2 * Math.PI * i / n;
            verts.Add((cx + rx * Math.Cos(angle),
                       cy + ry * Math.Sin(angle)));
        }

        // Draw edges (connect each vertex to the next)
        for (int i = 0; i < n; i++)
        {
            var (x0, y0) = verts[i];
            var (x1, y1) = verts[(i + 1) % n];
            DrawLine(x0, y0, x1, y1, EdgeChar);
        }

        // Draw center
        PlotChar((int)Math.Round(cx), (int)Math.Round(cy), CenterChar, ConsoleColor.DarkGray);

        // Draw vertices on top of edges
        foreach (var (vx, vy) in verts)
            PlotChar((int)Math.Round(vx), (int)Math.Round(vy), VertexChar, ConsoleColor.Cyan);
    }

    // DDA line rasteriser
    static void DrawLine(double x0, double y0, double x1, double y1, char ch)
    {
        double dx = x1 - x0, dy = y1 - y0;
        int steps = (int)Math.Max(Math.Abs(dx), Math.Abs(dy) * 2); // ×2 compensates aspect
        if (steps == 0) return;
        double sx = dx / steps, sy = dy / steps;
        double x = x0, y = y0;
        for (int i = 0; i <= steps; i++)
        {
            PlotChar((int)Math.Round(x), (int)Math.Round(y), ch, ConsoleColor.Green);
            x += sx; y += sy;
        }
    }

    static void PlotChar(int col, int row, char ch, ConsoleColor color)
    {
        if (col < 0 || col >= DrawWidth || row < 0 || row >= DrawHeight) return;
        Console.SetCursorPosition(Divider + col, DrawOriginRow + row);
        Console.ForegroundColor = color;
        Console.Write(ch);
        Console.ResetColor();
    }

    // ── Layout helpers ─────────────────────────────────────────────────────

    static void DrawDivider()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        for (int row = 0; row < DrawHeight + DrawOriginRow + 1; row++)
        {
            Console.SetCursorPosition(Divider - 1, row);
            Console.Write('│');
        }
        Console.ResetColor();
    }

    static void DrawLabel(string text, int row)
    {
        Console.SetCursorPosition(0, row);
        AnsiConsole.Markup($"[bold white] {text}[/]");
    }

    static void WriteLeft(int row, string text, bool markup = false)
    {
        Console.SetCursorPosition(1, row);
        Console.Write(new string(' ', LeftPanelWidth)); // clear line
        Console.SetCursorPosition(1, row);
        if (markup) AnsiConsole.Markup(text);
        else        Console.Write(text);
    }

    static void ClearLeftPanel(int fromRow, int toRow)
    {
        for (int r = fromRow; r <= toRow; r++)
            WriteLeft(r, "");
    }

    static void ClearDrawArea()
    {
        for (int r = 0; r < DrawHeight; r++)
        {
            Console.SetCursorPosition(Divider, DrawOriginRow + r);
            Console.Write(new string(' ', DrawWidth));
        }
    }

    // ── Data ───────────────────────────────────────────────────────────────

    static string GetShapeName(int n) => n switch
    {
        3  => "Triangle",
        4  => "Square",
        5  => "Pentagon",
        6  => "Hexagon",
        7  => "Heptagon",
        8  => "Octagon",
        9  => "Nonagon",
        10 => "Decagon",
        11 => "Hendecagon",
        12 => "Dodecagon",
        13 => "Tridecagon",
        14 => "Tetradecagon",
        15 => "Pentadecagon",
        16 => "Hexadecagon",
        17 => "Heptadecagon",
        18 => "Octadecagon",
        19 => "Enneadecagon",
        20 => "Icosagon",
        _  => $"{n}-gon"
    };
}
