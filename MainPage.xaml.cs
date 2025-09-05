// using Microsoft.Maui.Controls;
// using Microsoft.Maui.Graphics;
// using System;

// namespace FractalExplorer;

// public partial class MainPage : ContentPage
// {
// 	const int width = 400;
// 	const int height = 400;
// 	const int maxIterations = 1000;

// 	double mandelbrotXMin = -2.5, mandelbrotXMax = 1.0;
// 	double mandelbrotYMin = -1.0, mandelbrotYMax = 1.0;

// 	double juliaCRe = -0.7, juliaCIm = 0.27015;
// 	int count = 0;

// 	public MainPage()
// 	{
// 		InitializeComponent();
// 	}

// 	private void OnCounterClicked(object sender, EventArgs e)
// 	{
// 		count++;

// 		if (count == 1)
// 			CounterBtn.Text = $"Clicked {count} time";
// 		else
// 			CounterBtn.Text = $"Clicked {count} times";

// 		SemanticScreenReader.Announce(CounterBtn.Text);
// 	}


// 	private void GenerateFractals()
// 	{
// 		// Mandelbrot
// 		var mandelbrotBitmap = new Graphics.ImageBitmap(width, height);
// 		for (int px = 0; px < width; px++)
// 		{
// 			for (int py = 0; py < height; py++)
// 			{
// 				double x0 = mandelbrotXMin + (mandelbrotXMax - mandelbrotXMin) * px / (width - 1);
// 				double y0 = mandelbrotYMin + (mandelbrotYMax - mandelbrotYMin) * py / (height - 1);
// 				int iteration = MandelbrotIterations(x0, y0);
// 				mandelbrotBitmap.SetPixel(px, py, ColorFromIteration(iteration));
// 			}
// 		}
// 		MandelbrotImage.Source = mandelbrotBitmap;

// 		// Julia
// 		var juliaBitmap = new Graphics.ImageBitmap(width, height);
// 		double juliaXMin = -1.5, juliaXMax = 1.5;
// 		double juliaYMin = -1.0, juliaYMax = 1.0;

// 		for (int px = 0; px < width; px++)
// 		{
// 			for (int py = 0; py < height; py++)
// 			{
// 				double x = juliaXMin + (juliaXMax - juliaXMin) * px / (width - 1);
// 				double y = juliaYMin + (juliaYMax - juliaYMin) * py / (height - 1);
// 				int iteration = JuliaIterations(x, y, juliaCRe, juliaCIm);
// 				juliaBitmap.SetPixel(px, py, ColorFromIteration(iteration));
// 			}
// 		}
// 		JuliaImage.Source = juliaBitmap;
// 	}


// 	private int MandelbrotIterations(double x0, double y0)
// 	{
// 		double x = 0, y = 0;
// 		int iteration = 0;
// 		while (x * x + y * y <= 4 && iteration < maxIterations)
// 		{
// 			double xtemp = x * x - y * y + x0;
// 			y = 2 * x * y + y0;
// 			x = xtemp;
// 			iteration++;
// 		}
// 		return iteration;
// 	}

// 	private int JuliaIterations(double x, double y, double cRe, double cIm)
// 	{
// 		int iteration = 0;
// 		while (x * x + y * y <= 4 && iteration < maxIterations)
// 		{
// 			double xtemp = x * x - y * y + cRe;
// 			y = 2 * x * y + cIm;
// 			x = xtemp;
// 			iteration++;
// 		}
// 		return iteration;
// 	}


// 	private Color ColorFromIteration(int iteration)
// 	{
// 		if (iteration == maxIterations) return Colors.Black;
// 		int r = (iteration * 9) % 256;
// 		int g = (iteration * 7) % 256;
// 		int b = (iteration * 5) % 256;
// 		return Color.FromRgb(r, g, b);
// 	}

// 	// Mouse/finger move over Mandelbrot
// 	private void OnMandelbrotPointerMoved(object sender, PointerEventArgs e)
// 	{
// 		// Map pointer position to Mandelbrot complex plane
// 		var pos = e.GetPosition(MandelbrotImage);
// 		juliaCRe = mandelbrotXMin + (mandelbrotXMax - mandelbrotXMin) * pos.X / width;
// 		juliaCIm = mandelbrotYMin + (mandelbrotYMax - mandelbrotYMin) * pos.Y / height;
// 		GenerateFractals();
// 	}


// 	// Pan Mandelbrot
// 	private void OnMandelbrotPan(object sender, PanUpdatedEventArgs e)
// 	{
// 		if (e.StatusType == GestureStatus.Running)
// 		{
// 			double dx = (mandelbrotXMax - mandelbrotXMin) * e.TotalX / width;
// 			double dy = (mandelbrotYMax - mandelbrotYMin) * e.TotalY / height;
// 			mandelbrotXMin -= dx;
// 			mandelbrotXMax -= dx;
// 			mandelbrotYMin -= dy;
// 			mandelbrotYMax -= dy;
// 			GenerateFractals();
// 		}
// 	}

// 	// Pinch Zoom Mandelbrot
// 	private void OnMandelbrotPinch(object sender, PinchGestureUpdatedEventArgs e)
// 	{
// 		if (e.Status == GestureStatus.Running)
// 		{
// 			double scale = e.Scale;
// 			double centerX = (mandelbrotXMin + mandelbrotXMax) / 2;
// 			double centerY = (mandelbrotYMin + mandelbrotYMax) / 2;
// 			double widthHalf = (mandelbrotXMax - mandelbrotXMin) / 2 / scale;
// 			double heightHalf = (mandelbrotYMax - mandelbrotYMin) / 2 / scale;

// 			mandelbrotXMin = centerX - widthHalf;
// 			mandelbrotXMax = centerX + widthHalf;
// 			mandelbrotYMin = centerY - heightHalf;
// 			mandelbrotYMax = centerY + heightHalf;

// 			GenerateFractals();
// 		}
// 	}
// }




using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace FractalExplorer;

public partial class MainPage : ContentPage
{

    const int maxIterations = 1000;
	public const int FractalWidth = 400;
    public const int FractalHeight = 400;



    double mandelbrotXMin = -2.5, mandelbrotXMax = 1.0;
    double mandelbrotYMin = -1.0, mandelbrotYMax = 1.0;

    double juliaCRe = -0.7, juliaCIm = 0.27015;

    public MandelbrotDrawable MandelbrotDrawable { get; set; }
    public JuliaDrawable JuliaDrawable { get; set; }

    public MainPage()
    {
        InitializeComponent();

        MandelbrotDrawable = new MandelbrotDrawable(this);
        JuliaDrawable = new JuliaDrawable(this);

        BindingContext = this;

        // Trigger initial draw
        MandelbrotView.Invalidate();
        JuliaView.Invalidate();
    }



	public int MandelbrotIterations(double x0, double y0, out double zx, out double zy)
	{
		double x = 0, y = 0;
		int iteration = 0;
		while (x * x + y * y <= 4 && iteration < maxIterations)
		{
			double xtemp = x * x - y * y + x0;
			y = 2 * x * y + y0;
			x = xtemp;
			iteration++;
		}
		zx = x;
		zy = y;
		return iteration;
	}

	public int JuliaIterations(double x, double y, double cRe, double cIm, out double zx, out double zy)
	{
		int iteration = 0;
		while (x * x + y * y <= 4 && iteration < maxIterations)
		{
			double xtemp = x * x - y * y + cRe;
			y = 2 * x * y + cIm;
			x = xtemp;
			iteration++;
		}
		zx = x;
		zy = y;
		return iteration;
	}
	


	
    public int MandelbrotIterations(double x0, double y0)
	{
		double x = 0, y = 0;
		int iteration = 0;
		while (x * x + y * y <= 4 && iteration < maxIterations)
		{
			double xtemp = x * x - y * y + x0;
			y = 2 * x * y + y0;
			x = xtemp;
			iteration++;
		}
		return iteration;
	}
	
	// Pan (drag) Mandelbrot
	private void OnMandelbrotPan(object sender, PanUpdatedEventArgs e)
	{
		if (e.StatusType == GestureStatus.Running)
		{
			var (xmin, xmax, ymin, ymax) = GetMandelbrotBounds();

			double dx = (xmax - xmin) * e.TotalX / FractalWidth;
			double dy = (ymax - ymin) * e.TotalY / FractalHeight;

			mandelbrotXMin -= dx;
			mandelbrotXMax -= dx;
			mandelbrotYMin -= dy;
			mandelbrotYMax -= dy;

			MandelbrotView.Invalidate();
			JuliaView.Invalidate();
		}
	}

	// Pinch (zoom) Mandelbrot
	private void OnMandelbrotPinch(object sender, PinchGestureUpdatedEventArgs e)
	{
		if (e.Status == GestureStatus.Running)
		{
			var (xmin, xmax, ymin, ymax) = GetMandelbrotBounds();

			double centerX = (xmin + xmax) / 2;
			double centerY = (ymin + ymax) / 2;

			double scale = e.Scale;
			double widthHalf = (xmax - xmin) / 2 / scale;
			double heightHalf = (ymax - ymin) / 2 / scale;

			mandelbrotXMin = centerX - widthHalf;
			mandelbrotXMax = centerX + widthHalf;
			mandelbrotYMin = centerY - heightHalf;
			mandelbrotYMax = centerY + heightHalf;

			MandelbrotView.Invalidate();
			JuliaView.Invalidate();
		}
	}



	private void Mandelbrot_Tapped(object sender, TappedEventArgs e)
	{
		var pos = e.GetPosition(MandelbrotView);

		juliaCRe = mandelbrotXMin + (mandelbrotXMax - mandelbrotXMin) * pos.Value.X / FractalWidth;
		juliaCIm = mandelbrotYMin + (mandelbrotYMax - mandelbrotYMin) * pos.Value.Y / FractalHeight;

		JuliaView.Invalidate();
	}

    public int JuliaIterations(double x, double y, double cRe, double cIm)
	{
		int iteration = 0;
		while (x * x + y * y <= 4 && iteration < maxIterations)
		{
			double xtemp = x * x - y * y + cRe;
			y = 2 * x * y + cIm;
			x = xtemp;
			iteration++;
		}
		return iteration;
	}

    public Color ColorFromIteration(int iteration)
    {
        if (iteration == maxIterations) return Colors.Black;
        int r = (iteration * 9) % 256;
        int g = (iteration * 7) % 256;
        int b = (iteration * 5) % 256;
        return Color.FromRgb(r, g, b);
    }
	
	public Color ColorFromIteration1(int iteration)
	{
		if (iteration == maxIterations) 
			return Colors.Black;

		double t = (double)iteration / maxIterations;

		// Interpolate: red → blue
		int r = (int)(255 * (1 - t));  // red decreases
		int g = 0;                     // no green
		int b = (int)(255 * t);        // blue increases

		return Color.FromRgb(r, g, b);
	}

	public Color ColorFromIteration2(int iteration, double zx = 0, double zy = 0)
	{
		if (iteration >= maxIterations)
			return Colors.Black;

		// Smooth coloring using log to reduce banding
		double logZn = Math.Log(zx * zx + zy * zy) / 2;
		double nu = Math.Log(logZn / Math.Log(2)) / Math.Log(2);
		double smoothIter = iteration + 1 - nu;

		// Normalize between 0 and 1
		double t = smoothIter / maxIterations;

		// Gradient: red → orange → yellow → blue
		if (t < 0.3) // red → orange
			return Color.FromRgb(255, (int)(t / 0.3 * 128), 0);
		else if (t < 0.6) // orange → yellow
			return Color.FromRgb(255, 128 + (int)((t - 0.3) / 0.3 * 127), 0);
		else // yellow → blue
		{
			double u = (t - 0.6) / 0.4; // 0 → 1
			int r = (int)(255 * (1 - u));
			int g = (int)(255 * (1 - u * 0.5));
			int b = (int)(255 * u);
			return Color.FromRgb(r, g, b);
		}
	}

    public (double, double, double, double) GetMandelbrotBounds() =>
		(mandelbrotXMin, mandelbrotXMax, mandelbrotYMin, mandelbrotYMax);

    public (double, double) GetJuliaC() => (juliaCRe, juliaCIm);
}

public class MandelbrotDrawable : IDrawable
{
    private readonly MainPage _page;

    public MandelbrotDrawable(MainPage page) => _page = page;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var (xmin, xmax, ymin, ymax) = _page.GetMandelbrotBounds();

        for (int px = 0; px < MainPage.FractalWidth; px++)
        {
			for (int py = 0; py < MainPage.FractalHeight; py++)
			{
				double x0 = xmin + (xmax - xmin) * px / (MainPage.FractalWidth - 1);
				double y0 = ymin + (ymax - ymin) * py / (MainPage.FractalHeight - 1);
				int iteration = _page.MandelbrotIterations(x0, y0);
				canvas.FillColor = _page.ColorFromIteration(iteration);

				//int iteration = _page.MandelbrotIterations(x0, y0, out double zx, out double zy);
				//canvas.FillColor = _page.ColorFromIteration(iteration, zx, zy);
				canvas.FillRectangle(px, py, 1, 1);
            }
        }
    }
}

public class JuliaDrawable : IDrawable
{
    private readonly MainPage _page;

    public JuliaDrawable(MainPage page) => _page = page;

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        var (cRe, cIm) = _page.GetJuliaC();
        double juliaXMin = -1.5, juliaXMax = 1.5;
        double juliaYMin = -1.0, juliaYMax = 1.0;

        for (int px = 0; px < MainPage.FractalWidth; px++)
        {
            for (int py = 0; py < MainPage.FractalHeight; py++)
            {
                double x = juliaXMin + (juliaXMax - juliaXMin) * px / (MainPage.FractalWidth - 1);
                double y = juliaYMin + (juliaYMax - juliaYMin) * py / (MainPage.FractalHeight - 1);
				int iteration = _page.JuliaIterations(x, y, cRe, cIm);
				canvas.FillColor = _page.ColorFromIteration(iteration);
				//int iteration = _page.JuliaIterations(x, y, cRe, cIm, out double zx, out double zy);
				//canvas.FillColor = _page.ColorFromIteration(iteration, zx, zy);
                canvas.FillRectangle(px, py, 1, 1);
            }
        }
    }
}