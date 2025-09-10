using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace NightFight_Client
{
    /// <summary>
    /// Interaction logic for SelectionScreen.xaml
    /// </summary>
    public partial class SelectionScreen : Window
    {
        public string ipAddress = "192.168.1.11";
        public int port = 8080;
        public int classId;
        private bool classSelected = false;

        public SelectionScreen()
        {
            //barbarianImg.Source = new ImageSourceConverter().ConvertFromString("pack://application:,,,/AssemblyName;images/Berserker.jpg") as ImageSource;
            InitializeComponent();
            ShowDialog();
        }

        //private void BtnAccept_Click(object sender, RoutedEventArgs e)
        //{
        //    
        //}

        private void BtnConnect_Click(object sender, RoutedEventArgs e)
        {
            if (classSelected)
            {
                ipAddress = TbIp.Text;
                port = int.Parse(TbPort.Text);//int(TbPort.Text);
                DialogResult = true;
            }
        }
        private void BtnDisconnect_Click(object sender, RoutedEventArgs e)
        {

        }
        private void BtnBarbarian_Click(object sender, RoutedEventArgs e)
        {
            classId = 0;
            //classSelected = true;
            ipAddress = TbIp.Text;
            port = int.Parse(TbPort.Text);//int(TbPort.Text);
            DialogResult = true;

        }

        private void BtnMage_Click(object sender, RoutedEventArgs e)
        {
            classId = 1;
            //classSelected = true;
            ipAddress = TbIp.Text;
            port = int.Parse(TbPort.Text);//int(TbPort.Text);
            DialogResult = true;
        }

        private void BtnRanger_Click(object sender, RoutedEventArgs e)
        {
            classId = 2;
            //classSelected = true;
            ipAddress = TbIp.Text;
            port = int.Parse(TbPort.Text);//int(TbPort.Text);
            DialogResult = true;
        }

        private void BtnMonk_Click(object sender, RoutedEventArgs e)
        {
            classId = 3;
            //classSelected = true;
            ipAddress = TbIp.Text;
            port = int.Parse(TbPort.Text);//int(TbPort.Text);
            DialogResult = true;
        }
    }
}
