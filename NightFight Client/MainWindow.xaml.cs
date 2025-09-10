using System.Net.Sockets;
using System.Net;
using System.Windows;
using System.Windows.Media.Imaging;

namespace NightFight_Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class NightFightClient : Window
    {
        TcpClient tcpClient = new TcpClient();
        NetworkStream stream;
        byte[] buffer = new byte[4];

        Character myChar;
        List<string> mySkillList = new List<string>();
        Character oppChar;
        List<string> oppSkillList = new List<string>();

        string imagePath;

        int roundNo = 0;
        int mySkill = -1;
        int oppSkill = -1;
        int bytesRead = -1;
        int oppClassId = -1;
        bool isCharIdSent = false;
        bool skillSelected;
        public NightFightClient()
        {
            InitializeComponent();
            Connect();

            Show();
            Thread threadCommunication = new Thread(ClientCommunication) { IsBackground = true };
            threadCommunication.Start();
        }
        byte[] notReady = BitConverter.GetBytes(15);
        public void ClientCommunication()
        {
            try
            {
                stream = tcpClient.GetStream();
                buffer = BitConverter.GetBytes(15);
                stream.Write(buffer, 0, buffer.Length);
                int msgReceived = -1;
                int damageTaken = -1;

                // wyrzucic liczenie obrażeń i statów do serwera bo random ale trzeba otrzymywać skillId i obrażenia  - można rozbic na calcDmg() calcStats
                // dodać win/lose condition
                // dodać jakąś ikonke zamiast LbOppSkills
                while (tcpClient.Connected)
                {
                    if (stream.DataAvailable)
                    {
                        buffer = new byte[4];
                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                        if (bytesRead > 0)
                        {
                            msgReceived = BitConverter.ToInt32(buffer, 0);
                            switch (msgReceived)
                            {
                                case 10: // send mySkillID
                                    if (skillSelected)
                                    {
                                        buffer = BitConverter.GetBytes(mySkill);
                                        stream.Write(buffer, 0, buffer.Length);
                                        myChar.CalculateStats(mySkill);
                                        stream.Read(buffer, 0, buffer.Length); // damage dealt
                                        oppChar.Hp -= BitConverter.ToInt32(buffer, 0); // dodana
                                        skillSelected = false; // można jeszcze dodać feedback od servera
                                    }
                                    else
                                    {
                                        stream.Write(notReady, 0, notReady.Length);
                                    }
                                    break;
                                case 11: // get oppSkillID
                                    bytesRead = stream.Read(buffer, 0, buffer.Length); // oppSkill Id
                                    if (bytesRead > 0)
                                    {
                                        oppSkill = BitConverter.ToInt32(buffer, 0);
                                        stream.Read(buffer, 0, buffer.Length); // damage taken
                                        damageTaken = BitConverter.ToInt32(buffer, 0);

                                        if (oppSkill > -1 && oppSkill < 4) // dodać confirmation feedback - niepotrzebne
                                        {
                                            Dispatcher.Invoke(() =>
                                                TbLog.Text = $"Enemy used {oppSkillList[oppSkill]} and dealt {damageTaken} damage"); // tu wyrzucało out of bounds bo -1 był
                                            oppChar.CalculateStats(oppSkill);
                                            myChar.Hp -= damageTaken;
                                        }
                                        else
                                            MessageBox.Show("incorrect Skill Id received");
                                    }
                                    break;
                                case 12: // send myCharID
                                    buffer = BitConverter.GetBytes(myChar.ClassId);
                                    stream.Write(buffer, 0, buffer.Length);
                                    break;
                                case 13: // get oppCharID
                                    if (oppClassId == -1)
                                    {
                                        bytesRead = stream.Read(buffer, 0, buffer.Length);
                                        if (bytesRead > 0)
                                        {
                                            oppClassId = BitConverter.ToInt32(buffer, 0);
                                            oppChar = new Character(oppClassId);
                                            oppSkillList = oppChar.skillNames.ToList();
                                            Dispatcher.Invoke(() =>
                                            {
                                                myStats.DataContext = myChar;
                                                oppStats.DataContext = oppChar;
                                                //LbOppSkills.ItemsSource = oppSkillList;

                                                var uriSource = new Uri(myChar.imgPath, UriKind.Relative);
                                                myImage.Source = new BitmapImage(uriSource);

                                                uriSource = new Uri(oppChar.imgPath, UriKind.Relative);
                                                oppImage.Source = new BitmapImage(uriSource);
                                            });
                                        }
                                    }
                                    break;
                                default:
                                    MessageBox.Show($"komunikat od serwera: {msgReceived} (int) pozdro");
                                    break;
                            }
                        }
                    }
                    if (oppChar != null && oppChar.Hp < 1)
                    {
                        MessageBox.Show("You Won!!! :)");
                        break;
                    }
                    if (myChar.Hp < 1)
                    {
                        MessageBox.Show("You Lost :(");
                        break;
                    }
                }
                /*
                 272743 - midnight blue
                 faf5ef - white
                 f3d3ac - yellow
                 */
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.StackTrace); //   MessageBox.Show("cały czas to samo");
            }
            finally
            {
                tcpClient.Close();
                Dispatcher.Invoke(() =>
                Close());
            }
        }

        public void Connect() // connects and sends my char data to server
        {
            SelectionScreen selectionScreen = new SelectionScreen();

            if (selectionScreen.DialogResult == true)
            {
                myChar = new Character(selectionScreen.classId);
                mySkillList = myChar.skillNames.ToList();
                LbMySkills.ItemsSource = mySkillList;
                IPAddress iPAddress = IPAddress.Parse(selectionScreen.ipAddress);
                tcpClient.Connect(iPAddress, selectionScreen.port); // wyrzuca błąd "machine actively refused it" // selectionScreen.ipAddress, selectionScreen.port // chodzi o to że listener nie działa
                stream = tcpClient.GetStream();
                Console.WriteLine("Client connected");
            }

        }
        private void BtnAccept_Click(object sender, RoutedEventArgs e)
        {
            if (LbMySkills.SelectedItem != null)
            {
                if (myChar.Mana > myChar.skillManaCosts[LbMySkills.SelectedIndex])
                {
                    mySkill = LbMySkills.SelectedIndex;
                    skillSelected = true;
                }
                else
                    MessageBox.Show("Not enough mana");
            }
            else
            {
                MessageBox.Show("No Skill selected");
            }
        }

        private void BtnDisconnect_Click(object sender, RoutedEventArgs e)
        {
            if (tcpClient.Connected)
            {
                tcpClient.Close();
                this.Close();
            }
        }
    }
}