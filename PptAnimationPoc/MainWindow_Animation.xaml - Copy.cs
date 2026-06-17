using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace PptAnimationPoc
{
    public partial class MainWindow : Window
    {
        // Default effect length (PowerPoint "Medium" is ~0.5s; we use 0.7s so it's easy to see).
        private readonly Duration _dur = new Duration(TimeSpan.FromMilliseconds(700));

        public MainWindow()
        {
            InitializeComponent();
            ResetSlide();
        }

        // ----------------------------------------------------------------
        //  Individual effect buttons
        //  In the real app, each of these would be invoked from data read
        //  out of Aspose's slide.Timeline.MainSequence (one IEffect -> one
        //  call here, using effect.TargetShape / effect.Type / trigger).
        // ----------------------------------------------------------------

        private void FadeIn_Click(object sender, RoutedEventArgs e)
        {
            Status("Entrance: Fade In  (Title)");
            Fade(TitleText, 0, 1);
        }

        private void FlyIn_Click(object sender, RoutedEventArgs e)
        {
            Status("Entrance: Fly In from Left  (Box)");
            FlyInFromLeft(BoxShape, BoxTranslate, 450);
        }

        private void Wipe_Click(object sender, RoutedEventArgs e)
        {
            Status("Entrance: Wipe Left to Right  (green bar)");
            var anim = new RectAnimation(
                new Rect(0, 0, 0, 120),
                new Rect(0, 0, 430, 120),
                _dur)
            { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } };
            WipeClip.BeginAnimation(RectangleGeometry.RectProperty, anim);
        }

        private void Zoom_Click(object sender, RoutedEventArgs e)
        {
            Status("Entrance: Zoom / Grow  (Box)");
            BoxShape.BeginAnimation(OpacityProperty, null);
            BoxShape.Opacity = 1;
            var grow = new DoubleAnimation(0, 1, _dur)
            { EasingFunction = new BackEase { Amplitude = 0.35, EasingMode = EasingMode.EaseOut } };
            BoxScale.BeginAnimation(ScaleTransform.ScaleXProperty, grow);
            BoxScale.BeginAnimation(ScaleTransform.ScaleYProperty, grow);
        }

        private void Spin_Click(object sender, RoutedEventArgs e)
        {
            Status("Emphasis: Spin 360°  (Box)");
            BoxShape.BeginAnimation(OpacityProperty, null);
            BoxShape.Opacity = 1;
            var spin = new DoubleAnimation(0, 360, new Duration(TimeSpan.FromMilliseconds(900)));
            BoxRotate.BeginAnimation(RotateTransform.AngleProperty, spin);
        }

        private void MotionPath_Click(object sender, RoutedEventArgs e)
        {
            Status("Motion Path: curved path with rotation  (red dot)");
            var anim = new MatrixAnimationUsingPath
            {
                PathGeometry = BuildPath(),
                Duration = new Duration(TimeSpan.FromMilliseconds(2200)),
                DoesRotateWithTangent = true
            };
            DotMatrix.BeginAnimation(MatrixTransform.MatrixProperty, anim);
        }

        private void FadeOut_Click(object sender, RoutedEventArgs e)
        {
            Status("Exit: Fade Out  (Title)");
            Fade(TitleText, TitleText.Opacity, 0);
        }

        // ----------------------------------------------------------------
        //  Sequence player — mirrors PowerPoint's timeline using BeginTime
        //  offsets (this is the "After Previous" / "With Previous" model).
        // ----------------------------------------------------------------

        private void PlaySequence_Click(object sender, RoutedEventArgs e)
        {
            ResetSlide();
            Status("Playing entrance sequence (staggered 'After Previous' timing)…");

            Fade(TitleText, 0, 1, TimeSpan.Zero);                                   // step 1
            FlyInFromLeft(BoxShape, BoxTranslate, 450, TimeSpan.FromMilliseconds(700));   // step 2
            FlyInFromLeft(Bullet1, Bullet1Translate, 60, TimeSpan.FromMilliseconds(1400));// step 3
            FlyInFromLeft(Bullet2, Bullet2Translate, 60, TimeSpan.FromMilliseconds(1750));// step 4
            FlyInFromLeft(Bullet3, Bullet3Translate, 60, TimeSpan.FromMilliseconds(2100));// step 5
        }

        private void Reset_Click(object sender, RoutedEventArgs e) => ResetSlide();

        // ----------------------------------------------------------------
        //  Animation helpers
        // ----------------------------------------------------------------

        private void Fade(UIElement el, double from, double to, TimeSpan begin = default(TimeSpan))
        {
            var a = new DoubleAnimation(from, to, _dur) { BeginTime = begin };
            el.BeginAnimation(OpacityProperty, a);
        }

        private void FlyInFromLeft(UIElement el, TranslateTransform t, double distance,
                                   TimeSpan begin = default(TimeSpan))
        {
            el.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, _dur) { BeginTime = begin });
            var move = new DoubleAnimation(-distance, 0, _dur)
            {
                BeginTime = begin,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            t.BeginAnimation(TranslateTransform.XProperty, move);
        }

        private static PathGeometry BuildPath()
        {
            var fig = new PathFigure { StartPoint = new Point(0, 0) };
            fig.Segments.Add(new BezierSegment(
                new Point(250, -130), new Point(520, 130), new Point(770, 0), true));
            var geo = new PathGeometry();
            geo.Figures.Add(fig);
            return geo;
        }

        // ----------------------------------------------------------------
        //  Reset: detach running animations (BeginAnimation(prop, null))
        //  then restore base values so the slide returns to its start state.
        // ----------------------------------------------------------------

        private void ResetSlide()
        {
            // Opacity
            foreach (UIElement el in new UIElement[] { TitleText, BoxShape, Bullet1, Bullet2, Bullet3 })
            {
                el.BeginAnimation(OpacityProperty, null);
                el.Opacity = 0;
            }

            // Title transforms
            ClearDouble(TitleScale, ScaleTransform.ScaleXProperty, 1);
            ClearDouble(TitleScale, ScaleTransform.ScaleYProperty, 1);
            ClearDouble(TitleTranslate, TranslateTransform.XProperty, 0);

            // Box transforms
            ClearDouble(BoxScale, ScaleTransform.ScaleXProperty, 1);
            ClearDouble(BoxScale, ScaleTransform.ScaleYProperty, 1);
            ClearDouble(BoxRotate, RotateTransform.AngleProperty, 0);
            ClearDouble(BoxTranslate, TranslateTransform.XProperty, 0);

            // Bullet transforms
            ClearDouble(Bullet1Translate, TranslateTransform.XProperty, 60);
            ClearDouble(Bullet2Translate, TranslateTransform.XProperty, 60);
            ClearDouble(Bullet3Translate, TranslateTransform.XProperty, 60);

            // Wipe clip
            WipeClip.BeginAnimation(RectangleGeometry.RectProperty, null);
            WipeClip.Rect = new Rect(0, 0, 0, 120);

            // Motion dot
            DotMatrix.BeginAnimation(MatrixTransform.MatrixProperty, null);
            DotMatrix.Matrix = Matrix.Identity;

            Status("Reset. Click a button to play an effect.");
        }

        private static void ClearDouble(Animatable target, DependencyProperty prop, double baseValue)
        {
            ((IAnimatable)target).BeginAnimation(prop, null);
            target.SetValue(prop, baseValue);
        }

        private void Status(string s) => StatusText.Text = s;
    }
}