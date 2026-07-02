//336 minut
using System.Text.Encodings;
using System.IO;
using System.Text;
using System.Diagnostics;

namespace HexEdytor2026
{
    public partial class Hexedytor1 : Form
    {
        private Point Point1 = new Point(0, 0), Point2 = new Point(0, 0), Kursor = new Point(0, 0);
        private System.String NazwaPliku = "plik";
        private Byte[] Dane, DaneASCII, HEX, HEX2, HEX3;
        private Char[] Znaki;
        private Boolean Otworz = false, Zapisz = false, ObszarDanych = false, Unicode = false;
        private String Tekst = "00", ASCII = "................";
        private Int32 i = 0, i2 = 0, HEXi = 0;
        private UInt32 Przesuniecie = 0, PrzesuniecieKursora = 0;
        private FileStream FS = null;
        private FileInfo FI = null;
        private Rectangle ProstokatHEX, ProstokatTekst;
        private Graphics Graphics1;
        public Hexedytor1()
        {
            InitializeComponent();
            Dane = new Byte[1024];
            DaneASCII = new Byte[16];
            HEX = new Byte[2];
            HEX2 = new Byte[2];
            HEX3 = new Byte[8];
            Znaki = new char[2];
            this.pictureBox1.ClientSize = ClientSize;
            ProstokatTekst.Width = ProstokatHEX.Width = 25;
            ProstokatTekst.Height = ProstokatHEX.Height = 25;
            Text = "Hex edytor " + NazwaPliku;
            //Console.WriteLine("Konstruktor OK");
            //Dane[10] = (Byte)255;
            //Dane[11] = (Byte)17;
            OdczytajPlik();
            Refresh();
        }
        ~Hexedytor1()
        {
            NazwaPliku = "Dane.Destruktor.out.tmp";
            ZapiszPlik();
            Dane = null;
            DaneASCII = null;
            HEX3 = null;
            HEX2 = null;
            HEX = null;
        }
        private void ByteToString(Byte[] Src, ref UInt32 i)
        {
            Byte bajt = (Byte)(Src[i] >> 4);
            if (bajt > 9)
            {
                HEX2[0] = (Byte)(55 + bajt);
            }
            else
            {
                HEX2[0] = (Byte)(48 + bajt);
            }
            bajt = (Byte)(Src[i] & 0x0F);
            if (bajt > 9)
            {
                HEX2[1] = (Byte)(55 + bajt);
            }
            else
            {
                HEX2[1] = (Byte)(48 + bajt);
            }
            i++;
            Tekst = UTF8Encoding.UTF8.GetString(HEX2);
        }
        private void DDToString(UInt32 Liczba)
        {
            Byte bajt = 0;
            UInt32 i = 8;
            do
            {
                i--;
                bajt = (Byte)(Liczba & 0x0F);
                if (bajt > 9)
                {
                    HEX3[i] = (Byte)(55 + bajt);
                }
                else
                {
                    HEX3[i] = (Byte)(48 + bajt);
                }
                Liczba >>= 4;
            } while (i > 0);
            Tekst = UTF8Encoding.UTF8.GetString(HEX3);
        }
        private Boolean IsHexChar(Char Znak)
        {
            Znak = Char.ToUpper(Znak);
            if (Znak >= '0' && Znak <= '9')
            {
                return true;
            }
            if (Znak >= 'A' && Znak <= 'Z')
            {
                return true;
            }
            return false;

        }
        private Byte ToHexDigit(char z)
        {
            Byte l = 0;
            if (z > '9')
            {
                l = (Byte)(z - 55);
            }
            else
            {
                l = (Byte)(z - 48);
            }
            return l;
        }
        private void ToBytes(Byte[] Dest, Byte[] src, ref UInt32 i)
        {
            Byte l = 0;
            if (src[0] > 57)
            {
                l = (Byte)(src[0] - 55);
            }
            else
            {
                l = (Byte)(src[0] - 48);
            }
            l <<= 4;
            if (src[1] > 57)
            {
                l |= (Byte)(src[1] - 55);
            }
            else
            {
                l |= (Byte)(src[1] - 48);
            }
            Dest[i] = l;
        }
        private void ByteToASCII(Byte[] Src, ref UInt32 i)
        {
            i2 = 0;
            do
            {
                if (Src[i] < 0x20)
                {
                    DaneASCII[i2] = (Byte)'.';
                }
                else
                {
                    DaneASCII[i2] = (Byte)Src[i];
                }
                i++; i2++;
            } while (i2 < 16 && i < Src.Length);
            ASCII = UTF8Encoding.UTF8.GetString(DaneASCII);
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            UInt32 I, I2, I3, ITEMP = 0, OpisPrzesuniecie = 0;
            Graphics g = e.Graphics;
            Graphics1 = g;
            g.Clear(Color.White);

            //
            Point1.X = 0;
            Point1.Y = 0;
            Point2.X = 0; Point2.Y = 0;
            I = 0;
            I2 = (UInt32)Przesuniecie;
            if (Dane != null)
            {

                OpisPrzesuniecie = Przesuniecie;
                do
                {
                    I = 0;
                    ITEMP = (UInt32)I2;
                    Point2.X = 550;
                    ByteToASCII(Dane, ref ITEMP);
                    g.DrawString(ASCII, Font, Brushes.DarkBlue, Point2);
                    DDToString(OpisPrzesuniecie);
                    OpisPrzesuniecie += 16;
                    g.DrawString(Tekst, Font, Brushes.DarkBlue, Point1);
                    Point1.X = 100;
                    do
                    {
                        if (I == 8)
                        {
                            Point1.X += 25;
                        }

                        if (I == 16)
                        {
                            Point1.X += 25;

                        }
                        else
                        {
                            ByteToString(Dane, ref I2);


                            //g.DrawString(ASCII[(int)I].ToString(), Font, Brushes.DarkBlue, Point2);
                        }
                        g.DrawString(Tekst, Font, Brushes.DarkBlue, Point1);


                        I++;//I2++;
                        Point1.X += 25;
                        Point2.X += 25;
                    } while (Point1.X <= 500 || I < 16);
                    Point1.Y += 25;
                    Point2.Y += 25;
                    Point1.X = 0;
                } while (Point1.Y <= ClientSize.Height);
                ProstokatHEX.X = Kursor.X * 25 + 100;
                ProstokatTekst.Y = ProstokatHEX.Y = Kursor.Y * 25;
                if (Kursor.X >= 16)
                {
                    ProstokatHEX.X += 50;
                }
                else
                    if (Kursor.X >= 8)
                    {
                        ProstokatHEX.X += 25;
                    }
                ProstokatTekst.X = 500 + (Kursor.X + 2) * 25;
                g.DrawRectangle(Pens.Orange, ProstokatHEX);
                g.DrawRectangle(Pens.Orange, ProstokatTekst);
            }
            g.Flush();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            // e.Location.X;
            // e.Location.Y;
            ToHexControlPosition(e.Location);
        }



        private void oProgramieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hexedytor 2026\r\nnapisane w Visual Studio 2026 (wersja próbna)", "Info", MessageBoxButtons.OK);
        }

        private void nowyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dane = new Byte[1024];
        }

        private void otworzToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
            Otworz = true;
        }

        private void zapiszToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZapiszPlik();
        }

        private void zapiszJakoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog2.ShowDialog();
            Zapisz = true;
        }

        private void wyjścieToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Close();
        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (Otworz)
            {
                Text = NazwaPliku = openFileDialog1.FileName;
                MessageBox.Show(openFileDialog1.FileName + "\r\n" + openFileDialog1.InitialDirectory + "\r\n" + openFileDialog1.ToString());
                OdczytajPlik();
            }
            Otworz = false;
            Update();
        }

        private void openFileDialog2_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (Zapisz)
            {
                Text = NazwaPliku = openFileDialog2.FileName;
                ZapiszPlik();
            }
            Zapisz = false;

            Update();
        }
        private void ToHexControlPosition(Point PointSrc)
        {
            Kursor.X = PointSrc.X / 25;
            //ObszarDanych = true;
            if (PointSrc.X >= 550)
            {
                Kursor.X -= 6;
                //ObszarDanych = false;
            }
            else if (PointSrc.X >= 300)
            {
                Kursor.X -= 5;

            }
            else if (PointSrc.X >= 100)
            {
                Kursor.X -= 4;

            }
            Kursor.Y = PointSrc.Y / 25;
            PrzesuniecieKursora = (UInt32)(Kursor.Y * 16 + Przesuniecie + Kursor.X);

        }
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            ToHexControlPosition(e.Location);
            Refresh();
        }

        private void Hexedytor1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //UInt32 i = 0;

            Char znak = Char.ToUpper(e.KeyChar);

            if (!Unicode && Kursor.X >= 16)
            {
                Dane[PrzesuniecieKursora - 16] = (Byte)e.KeyChar;
                PrzesuniecieKursora++;
                Kursor.X++;
            }
            else if (Unicode && Kursor.X >= 16)
            {
                Dane[PrzesuniecieKursora - 16] = (Byte)e.KeyChar;
                Dane[PrzesuniecieKursora - 15] = (Byte)0;
                PrzesuniecieKursora += 2;
                Kursor.X += 2;
            }
            else if (IsHexChar(znak))
            {
                if (HEXi == 0)
                {
                    HEX[HEXi] = (Byte)znak;
                    HEXi++;
                }
                else
                {
                    HEX[HEXi] = (Byte)znak;
                    //MessageBox.Show(UTF8Encoding.UTF8.GetString(HEX));
                    ToBytes(Dane, HEX, ref PrzesuniecieKursora);
                    Kursor.X++; PrzesuniecieKursora++;
                    HEXi = 0;
                }
            }

            //MessageBox.Show(e.KeyChar.ToString());
            Refresh();
        }

        private void Hexedytor1_SizeChanged(object sender, EventArgs e)
        {
            this.pictureBox1.ClientSize = ClientSize;
            Update();
        }
        private void OdczytajPlik()
        {
            FS = new FileStream(NazwaPliku, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            using (FS)
            {
                FI = new FileInfo(NazwaPliku);
                Dane = new Byte[(Int32)FI.Length];
                FS.Read(Dane, 0, Dane.Length);
                FS.Close();
            }
        }
        private void ZapiszPlik()
        {
            FS = new FileStream(NazwaPliku, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            using (FS)
            {
                //FS.Position
                FS.Write(Dane, 0, Dane.Length);
                FS.Close();
            }
        }

        private void GdyKlawiszZwolniony(object sender, KeyEventArgs e)
        {
            switch ((Int32)e.KeyValue)
            {
                case (Int32)Keys.Up:
                    Kursor.Y--;
                    PrzesuniecieKursora -= 16;
                    break;
                case
                    (Int32)Keys.Right:
                    Kursor.X++;
                    PrzesuniecieKursora++;
                    break;
                case
                    (Int32)Keys.Down:
                    Kursor.Y++;
                    PrzesuniecieKursora += 16;
                    break;
                case
                    (Int32)Keys.Left:
                    Kursor.X--;
                    PrzesuniecieKursora--;
                    break;
                case (Int32)Keys.PageUp:
                    Przesuniecie -= 16;
                    break;
                case (Int32)Keys.PageDown:
                    Przesuniecie += 16;
                    break;
                case (Int32)Keys.F12:
                    if (!Unicode)
                    {
                        Unicode = true;
                    }
                    else
                    {
                        Unicode = false;
                    }
                    break;
            }
            Refresh();
        }

        
    }
}
