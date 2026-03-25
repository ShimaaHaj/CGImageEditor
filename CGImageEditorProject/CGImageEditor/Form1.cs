using System;
using System.Drawing;
using System.Windows.Forms;

namespace ImageEditor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            m_openFileDialog.Title = "Open Your Picture";
            m_openFileDialog.Filter = "Png Image|*.png|Jpeg Image|*.jpg|All Files|*.*";
            if (m_openFileDialog.ShowDialog() == DialogResult.OK)
            {
                m_myPicture.Image = Image.FromFile(m_openFileDialog.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            m_saveFileDialog.InitialDirectory = Environment.CurrentDirectory;
            m_saveFileDialog.Title = "Save The Picture";
            m_saveFileDialog.Filter = "PNG Image|*.png|All Files|*.*";
            if (m_saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                m_myPicture.Image.Save(m_saveFileDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        private void negativeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap currentImage = (Bitmap)m_myPicture.Image;
            for (int i = 0; i < currentImage.Width; ++i)
            {
                for (int j = 0; j < currentImage.Height; ++j)
                {
                    Color ijColor = currentImage.GetPixel(i, j);
                    Color negColor = Color.FromArgb(255 - ijColor.R, 255 - ijColor.G, 255 - ijColor.B);
                    currentImage.SetPixel(i, j, negColor);
                }
            }
            m_myPicture.Invalidate();
        }

        private void blackWhiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bitmap currentImage = (Bitmap)m_myPicture.Image;
            for (int i = 0; i < currentImage.Width; ++i)
            {
                for (int j = 0; j < currentImage.Height; ++j)
                {
                    Color ijColor = currentImage.GetPixel(i, j);
                    int greyLevel = (ijColor.R + ijColor.G + ijColor.B) / 3;
                    if (greyLevel > 255) greyLevel = 255;
                    Color bwColor = Color.FromArgb(greyLevel, greyLevel, greyLevel);
                    currentImage.SetPixel(i, j, bwColor);
                }
            }
            m_myPicture.Invalidate();
        }













































        // ###########################################################################
        // ########################## دالة زيادة الاضاءة +10 ############################
        // ###########################################################################
        private void brightnessPlusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO HW1
            if (m_myPicture.Image == null)
            {
                MessageBox.Show("No image loaded!");
                return;
            }

            Bitmap currentImage = (Bitmap)m_myPicture.Image;

            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color oldColor = currentImage.GetPixel(x, y);

                    int r = oldColor.R + 10; if (r > 255) r = 255;
                    int g = oldColor.G + 10; if (g > 255) g = 255;
                    int b = oldColor.B + 10; if (b > 255) b = 255;

                    Color newColor = Color.FromArgb(r, g, b);

                    currentImage.SetPixel(x, y, newColor);
                }
            }

            m_myPicture.Invalidate();
            MessageBox.Show("Done. Brightness increased by +10.");
        }













































        // ###########################################################################
        // ########################## دالة تقليل الاضاءة -10 ############################
        // ###########################################################################
        private void brightnessMinusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO HW1
            if (m_myPicture.Image == null)
            {
                MessageBox.Show("No image loaded!");
                return;
            }

            Bitmap currentImage = (Bitmap)m_myPicture.Image;

            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color oldColor = currentImage.GetPixel(x, y);

                    int r = oldColor.R - 10; if (r < 0) r = 0;
                    int g = oldColor.G - 10; if (g < 0) g = 0;
                    int b = oldColor.B - 10; if (b < 0) b = 0;

                    Color newColor = Color.FromArgb(r, g, b);

                    currentImage.SetPixel(x, y, newColor);
                }
            }

            m_myPicture.Invalidate();
            MessageBox.Show("Done. Brightness decreased by -10.");
        }













































        // ###########################################################################
        // ########################## دالة التباين مضروبة في 1.1 ############################
        // ###########################################################################
        private void contrastPlusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO HW1
            if (m_myPicture.Image == null)
            {
                MessageBox.Show("No image loaded!");
                return;
            }

            Bitmap currentImage = (Bitmap)m_myPicture.Image;
            double contrast = 1.1;

            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color oldColor = currentImage.GetPixel(x, y);

                    int newR = (int)((oldColor.R - 128) * contrast + 128);
                    int newG = (int)((oldColor.G - 128) * contrast + 128);
                    int newB = (int)((oldColor.B - 128) * contrast + 128);

                    if (newR > 255) newR = 255; if (newR < 0) newR = 0;
                    if (newG > 255) newG = 255; if (newG < 0) newG = 0;
                    if (newB > 255) newB = 255; if (newB < 0) newB = 0;

                    Color newColor = Color.FromArgb(newR, newG, newB);

                    currentImage.SetPixel(x, y, newColor);
                }
            }

            m_myPicture.Invalidate();
            MessageBox.Show("Done. Contrast increased by ×1.1.");
        }













































        // ###########################################################################
        // ########################## دالة اخفاء الاسطر الزوجية ############################
        // ###########################################################################
        private void stippleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO HW1
            if (m_myPicture.Image == null)
            {
                MessageBox.Show("No image loaded!");
                return;
            }

            Bitmap currentImage = (Bitmap)m_myPicture.Image;

            for (int y = 0; y < currentImage.Height; y++)
            {
                if (y % 2 == 0)
                {
                    for (int x = 0; x < currentImage.Width; x++)
                    {
                        currentImage.SetPixel(x, y, Color.Black);
                    }
                }
            }

            m_myPicture.Invalidate();
            MessageBox.Show("Done. Even rows turned to black.");
        }













































        // ###########################################################################
        // ########################## دالة تشويش الصورة ############################
        // ###########################################################################
        private void blurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // This operation is repeated several times in order to 
            // better emphasize the blue effect
            if (m_myPicture.Image == null)
            {
                MessageBox.Show("No image loaded!");
                return;
            }

            for (int k = 0; k < 5; ++k)
            {
                Bitmap currentImage = (Bitmap)m_myPicture.Image;
                Bitmap copiedImage = (Bitmap)m_myPicture.Image.Clone();








                // TODO HW1
                for (int x = 0; x < currentImage.Width; ++x)
                {
                    for (int y = 0; y < currentImage.Height; ++y)
                    {
                        int totalR = 0, totalG = 0, totalB = 0, count = 0;

                        for (int dx = -1; dx <= 1; ++dx)
                        {
                            for (int dy = -1; dy <= 1; ++dy)
                            {
                                int neighborX = x + dx;
                                int neighborY = y + dy;

                                if (neighborX >= 0 && neighborX < currentImage.Width &&
                                    neighborY >= 0 && neighborY < currentImage.Height)
                                {
                                    Color neighborColor = currentImage.GetPixel(neighborX, neighborY);
                                    totalR += neighborColor.R;
                                    totalG += neighborColor.G;
                                    totalB += neighborColor.B;
                                    count++;
                                }
                            }
                        }

                        int avgR = totalR / count;
                        int avgG = totalG / count;
                        int avgB = totalB / count;

                        copiedImage.SetPixel(x, y, Color.FromArgb(avgR, avgG, avgB));
                    }
                }

                m_myPicture.Image = copiedImage;
            }

            m_myPicture.Invalidate();
            MessageBox.Show("Done. Blur applied.");
        }













































        // ###########################################################################
        // ########################## دالة ادارة تدوير الصورة بنسبة 20 ############################
        // ###########################################################################
        private void shiftRightToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // TODO HW1
            if (m_myPicture.Image == null)
            {
                MessageBox.Show("No image loaded!");
                return;
            }

            Bitmap currentImage = (Bitmap)m_myPicture.Image;

            int shift = (int)(currentImage.Width * 0.2);
            if (shift <= 0) shift = 1;

            Bitmap newImage = new Bitmap(currentImage.Width, currentImage.Height);

            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {

                    int newX = x + shift;
                    if (newX >= currentImage.Width) newX -= currentImage.Width;

                    newImage.SetPixel(newX, y, currentImage.GetPixel(x, y));
                }
            }

            m_myPicture.Image = newImage;
            m_myPicture.Invalidate();
            MessageBox.Show("Done. Shifted right by 20%.");
        }























































































        // في المهمة الأولى في بند "أ" تم إدراج مصفوفة ألوان ذات تدريج رمادي فاتح بقيم محددة.
        // هذه القيم تتركز ضمن مجال مرتفع ومتقارب، مما يجعل الصورة تبدو ساطعة وبتباين ضعيف.
        // ولتسهيل تحليل توزيع الإضاءة والتباين، تم إنشاء تمثيل هيستوغرامي لهذه القيم.
        // لذلك صُممت هذه الدالة لتحاكي بدقة القيم الأصلية للمصفوفة، وإضفاء تمثيل بصري يوضح كيف يؤدي تقارب القيم إلى صورة باهتة قليلة التفاصيل.
        // ############################################################################################################
        // ########################## سؤال 4 في المهمة بند "أ" صورة بتدريج فاتحة ############################
        // ############################################################################################################
        private void سؤال4أToolStripMenuItem_Click(object sender, EventArgs e)
        {
            m_myPicture.Image = new Bitmap("Images/Image2.png");

            MessageBox.Show(
               "تمت العملية بنجاح.\n\n" +
               "القيم لكل بكسل:\n" +
               "210, 215, 220, 225, 252\n\n" +
               "الإضاءة (Brightness): \r\nتظهر الصورة ذات إضاءة مرتفعة، لأن معظم القيم تقع في المجال العالي القريب من 255.\r\n" +
               "التباين (Contrast): \r\nيظهر التباين منخفضًا نسبيًا، لأن القيم متقاربة ومحصورة ضمن مجال ضيق، \r\nمما يقلل الفروق الواضحة بين المناطق المختلفة في الصورة.\r\n"
            );
        }

        // في المهمة الأولى في بند "ب" تم إنقاص مقدار ثابت من جميع قيم التدرج الرمادي في المصفوفة.
        // هذا التغيير يؤدي إلى خفض مستوى الإضاءة العام للصورة، مع بقاء الفروق النسبية بين القيم كما هي.
        // ولتوضيح هذا الأثر بصريًا، تم إنشاء تمثيل هيستوغرامي للقيم الجديدة بعد التعديل.
        // لذلك صُممت هذه الدالة لتحاكي القيم الناتجة بعد إنقاصها، وإضفاء تمثيل بصري يوضح كيف تصبح الصورة أغمق مع الحفاظ على نفس بنية التباين.
        // ############################################################################################################
        // ########################## سؤال 4 في المهمة بند "ب" صورة بتدريج غامق ############################
        // ############################################################################################################
        private void سؤال4بToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (m_myPicture.Image != null)
            {
                m_myPicture.Image.Dispose();
                m_myPicture.Image = null;
            }

            // تحميل الصورة من المجلد
            Bitmap currentImage = new Bitmap("Images/Image2.png");

            // السير على كل بكسل وإنقاص 150
            for (int x = 0; x < currentImage.Width; x++)
            {
                for (int y = 0; y < currentImage.Height; y++)
                {
                    Color oldColor = currentImage.GetPixel(x, y);

                    int r = oldColor.R - 150;
                    if (r < 0) r = 0;

                    int g = oldColor.G - 150;
                    if (g < 0) g = 0;

                    int b = oldColor.B - 150;
                    if (b < 0) b = 0;

                    Color newColor = Color.FromArgb(r, g, b);

                    currentImage.SetPixel(x, y, newColor);
                }
            }

            // عرض الصورة المعدلة
            m_myPicture.Image = currentImage;

            m_myPicture.Invalidate();

            MessageBox.Show(
               "تمت العملية بنجاح.\n\n" +
               "القيم الجديدة بعد إنقاص 150- من كل بكسل:\n" +
               "60, 65, 70, 75, 102\n\n" +
               "الإضاءة (Brightness):\n" +
               "أصبحت الإضاءة داكنة، لأن القيم انتقلت إلى مجال أٌقرب من 0 .\n\n" +
               "التباين (Contrast):\n" +
               "يبقى التباين دون تغيير، لأن الفروق النسبية بين القيم بقيت ثابتة، \r\nإذ تم طرح نفس المقدار من جميع البكسلات دون تغيير توزيعها.\r\n"
            );
        }

        // في المهمة الأولى في بند "ج" طُلب إجراء عمليات حسابية على القيم بهدف تحسين وضوح الصورة.
        // لتحقيق ذلك، تم إعادة توزيع القيم بحيث تمتد عبر مجال أوسع، مما يزيد الفروق بين البكسلات.
        // هذا التوسّع في المجال يعزز التباين، ويساعد على إبراز التفاصيل التي كانت غير واضحة سابقًا.
        // لذلك صُممت هذه الدالة لتحاكي عملية إعادة توزيع القيم، وإضفاء تمثيل بصري يوضح كيف يؤدي توسيع المجال إلى صورة أكثر وضوحًا وتباينًا.
        // ############################################################################################################
        // ########################## سؤال 4 في المهمة بند "ج" عملية الحل ############################
        // ############################################################################################################
        private void سؤال4الحلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (m_myPicture.Image != null)
            {
                m_myPicture.Image.Dispose();
                m_myPicture.Image = null;
            }

            m_myPicture.Image = new Bitmap("Images/Image2.png");

            Bitmap currentImage = (Bitmap)m_myPicture.Image;

            int oldMax = GetOldMaxPixel(currentImage);
            int oldMin = GetOldMinPixel(currentImage);

            double c = GetContrastC(oldMin, oldMax);
            double b = GetBrightnessB(c, oldMin);

            ApplyLinearStretch(currentImage, c, b);

            m_myPicture.Invalidate();

            MessageBox.Show(
                "تم تحسين وضوح الصورة (Stretch).\n\n" +
                "OldMin = " + oldMin + "\n" +
                "OldMax = " + oldMax + "\n" +
                "C = " + c.ToString("0.00") + "\n" +
                "B = " + b.ToString("0.0")
            );
        }

        //
        private int GetOldMaxPixel(Bitmap img)
        {
            int maxVal = 0;

            for (int x = 0; x < img.Width; x++)
            {
                for (int y = 0; y < img.Height; y++)
                {
                    Color c = img.GetPixel(x, y);
                    int val = c.R; // للصورة الرمادية: R=G=B

                    if (val > maxVal) maxVal = val;
                }
            }

            return maxVal;
        }

        //
        private int GetOldMinPixel(Bitmap img)
        {
            int minVal = 255;

            for (int x = 0; x < img.Width; x++)
            {
                for (int y = 0; y < img.Height; y++)
                {
                    Color c = img.GetPixel(x, y);
                    int val = c.R;

                    if (val < minVal) minVal = val;
                }
            }

            return minVal;
        }

        //
        private double GetContrastC(int oldMin, int oldMax)
        {
            int range = oldMax - oldMin;
            if (range == 0) return 1.0; // حماية إذا الصورة كلها نفس القيمة

            double c = 255.0 / range;
            return c;
        }

        //
        private double GetBrightnessB(double c, int oldMin)
        {
            double b = -(c * oldMin);
            return b;
        }

        //
        private void ApplyLinearStretch(Bitmap img, double c, double b)
        {
            for (int x = 0; x < img.Width; x++)
            {
                for (int y = 0; y < img.Height; y++)
                {
                    Color oldColor = img.GetPixel(x, y);

                    int oldVal = oldColor.R; // رمادي
                    int newVal = (int)(c * oldVal + b);

                    if (newVal < 0) newVal = 0;
                    if (newVal > 255) newVal = 255;

                    Color newColor = Color.FromArgb(newVal, newVal, newVal);
                    img.SetPixel(x, y, newColor);
                }
            }
        }
    }
}
