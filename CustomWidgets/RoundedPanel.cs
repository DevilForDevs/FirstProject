using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FirstProject.CustomWidgets
{
    public class RoundedPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public int CornerRadius { get; set; } = 20;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public bool Rounded { get; set; } = true;

        public RoundedPanel()
        {
            this.Resize += (s, e) => ApplyRegion();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }

        private void ApplyRegion()
        {
            if (!Rounded)
            {
                this.Region = null;
                return;
            }

            Rectangle rect = this.ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int r = CornerRadius;

                if (r <= 0)
                {
                    path.AddRectangle(rect);
                }
                else
                {
                    int d = r * 2;
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);

                    path.CloseFigure();
                }

                Region oldRegion = this.Region;
                this.Region = new Region(path);
                oldRegion?.Dispose();
            }
        }
    }
}