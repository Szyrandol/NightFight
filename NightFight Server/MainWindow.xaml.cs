using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace NightFight_Server
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        TcpListener listener = null;
        Thread serverListen;
        private static string publicIP;
        private static string localIP;
        private List<TcpClient> clientList = new List<TcpClient>();
        public List<TcpClient> ClientList
        {
            get { return clientList; }
            set { clientList = value; OnPropertyChanged(nameof(ClientList)); 
            }
        }
        private ObservableCollection<string> clientIPList = new();
        public ObservableCollection<string> ClientIPList
        {
            get { return clientIPList; }
            set { clientIPList = value; OnPropertyChanged(nameof(ClientIPList)); }
        }
        public MainWindow() 
        {
            InitializeComponent();

            var externalIpTask = GetExternalIpAddress(ip =>
            {
                // Update the UI from the UI thread
                Dispatcher.Invoke(() =>
                {
                    TbPublicIP.Text = ip;
                });
            });
            localIP = GetLocalIPAddress();
            TbLocalIP.Text = localIP;

            LbClientList.ItemsSource = clientIPList;
            serverListen = new Thread(StartServer) { IsBackground = true };
            serverListen.Start();
            Show();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public static async Task GetExternalIpAddress(Action<string> updateIpAction)
        {
            var externalIpString = (await new HttpClient().GetStringAsync("https://icanhazip.com/"))
                .Replace("\\r\\n", "").Replace("\\n", "").Trim();
            if (!IPAddress.TryParse(externalIpString, out var ipAddress)) ipAddress = IPAddress.Loopback;
            var publicIP = ipAddress.ToString();

            // Call the action to update the UI
            updateIpAction(publicIP);
        }
        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }
        private void StartServer()
        {
            try
            {
                listener = new TcpListener(IPAddress.Parse(localIP), 8080); //IPAddress.Parse("127.0.0.1") //IPAddress.Any
                listener.Start();
                while (true) // while true
                {
                    if (listener.Pending()) //if(listener.Pending() && clientList.Count < 2)
                    {
                        TcpClient client = listener.AcceptTcpClient();
                        clientList.Add(client);// dodanie do funkcyjnej listy klientów

                        // dodawanie do observable collection klinetów
                        IPEndPoint remoteIpEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
                        string str = $"Client {ClientIPList.Count + 1}, IP Address: {remoteIpEndPoint.Address}";
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            ClientIPList.Add(str);
                            MessageBox.Show($"Player {ClientIPList.Count} connected");
                        });

                        
                        if (clientList.Count % 2 == 0) // nowy wątek dla 2 ostatnich klientów
                        {
                            Thread threadHandleClients = new Thread(() => HandleClients(clientList[clientList.Count - 2], clientList[clientList.Count - 1])) { IsBackground = true };
                            threadHandleClients.Start();
                        }
                    }
                }
                //}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.StackTrace);
            }
            finally
            {
                if (listener != null)
                {
                    listener.Stop();
                }
            }
        }
        private static bool IsSkillID(byte[] id)
        {
            int intID = BitConverter.ToInt32(id, 0);
            return !(intID > 3 || intID < 0);
        }
        private void HandleClients(TcpClient client1, TcpClient client2)
        {
            try
            {
                NetworkStream stream1 = client1.GetStream();
                NetworkStream stream2 = client2.GetStream();
                //using (NetworkStream stream1 = client1.GetStream())
                //using (NetworkStream stream2 = client2.GetStream())
                //{
                byte[] buffer1 = new byte[4];
                byte[] buffer2 = new byte[4];
                int bytesRead1, bytesRead2;

                int charClassId1 = -1;
                int charClassId2 = -1;

                byte[] getSkillMsg = BitConverter.GetBytes(10);
                byte[] sendSkillMsg = BitConverter.GetBytes(11);
                byte[] getCharMsg = BitConverter.GetBytes(12);
                byte[] sendCharMsg = BitConverter.GetBytes(13);

                // przyjęcie potwierdzenia o połączeniu
                stream1.Read(buffer1);
                stream2.Read(buffer2);

                // wysłanie komunikatu o oczekiwaniu na own class ID
                stream1.Write(getCharMsg, 0, getCharMsg.Length);
                stream2.Write(getCharMsg, 0, getCharMsg.Length);

                // przyjęcie classID
                stream1.Read(buffer1);
                stream2.Read(buffer2);

                //wysyłanie komunikatu o wysyłaniu enemy Class ID
                stream1.Write(sendCharMsg, 0, sendCharMsg.Length);
                stream2.Write(sendCharMsg, 0, sendCharMsg.Length);

                //wysyłanie oppClassID
                stream1.Write(buffer2, 0, buffer2.Length);
                stream2.Write(buffer1, 0, buffer1.Length);

                charClassId1 = BitConverter.ToInt32(buffer1, 0);
                charClassId2 = BitConverter.ToInt32(buffer2, 0);
                Character char1 = new Character(charClassId1);
                Character char2 = new Character(charClassId2);


                int skillID1 = -1;
                int skillID2 = -1;
                int damage1 = 0;
                int damage2 = 0;
                //bool 

                bool newRound1 = true;
                bool newRound2 = false;
                bool takingDamge1 = false;
                bool takingDamge2 = false;

                while (true)
                {
                    if (newRound1) // wysłanie komunikatu o oczekiwaniu na own Skill ID
                    {
                        stream1.Write(getSkillMsg, 0, getSkillMsg.Length);

                        stream1.Read(buffer1, 0, buffer1.Length);
                        if (IsSkillID(buffer1)) // 
                        {
                            skillID1 = BitConverter.ToInt32(buffer1, 0); //
                            damage1 = Character.CalculateDamageAndStats(char1, char2, skillID1); //
                            buffer1 = BitConverter.GetBytes(damage1); //
                            stream1.Write(buffer1, 0, buffer1.Length); // odsyła zadane obrażenia
                            // dodac powiadomienie klienta o incoming message - ile dmg
                            // dodać odsyłanie wiadomości o zadaniu dmg
                            newRound1 = false;
                            takingDamge2 = true;
                        }
                    }
                    else if (takingDamge1)
                    {
                        //
                        stream1.Write(sendSkillMsg, 0, sendSkillMsg.Length); // powiadomienie o nadchodzącej wiadomości
                        buffer1 = BitConverter.GetBytes(skillID2);
                        stream1.Write(buffer1, 0, buffer1.Length); //  skillID2
                        buffer1 = BitConverter.GetBytes(damage2);
                        damage2 = -1;
                        stream1.Write(buffer1, 0, buffer1.Length); // damage2

                        takingDamge1 = false;
                        newRound1 = true;
                        // zamiana na newRound2 = true; bez zmiany else na else if sprawia że wykonuje się tylko to
                    }
                    if (newRound2) // wysłanie komunikatu o oczekiwaniu na own Skill ID
                    {
                        stream2.Write(getSkillMsg, 0, getSkillMsg.Length);
                        stream2.Read(buffer2, 0, buffer2.Length);
                        if (IsSkillID(buffer2))
                        {
                            skillID2 = BitConverter.ToInt32(buffer2, 0); //
                            damage2 = Character.CalculateDamageAndStats(char2, char1, skillID2); //
                            buffer2 = BitConverter.GetBytes(damage2); //
                            stream2.Write(buffer2, 0, buffer2.Length); // odsyła zadane obrażenia

                            newRound2 = false;
                            takingDamge1 = true;
                        }
                    }
                    else if (takingDamge2)
                    {
                        stream2.Write(sendSkillMsg, 0, sendSkillMsg.Length);
                        buffer2 = BitConverter.GetBytes(skillID1);
                        stream2.Write(buffer2, 0, buffer2.Length);
                        buffer2 = BitConverter.GetBytes(damage1);
                        damage1 = -1;
                        stream2.Write(buffer2, 0, buffer2.Length);

                        takingDamge2 = false;
                        newRound2 = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                client1.Close();
                client2.Close();
                Console.WriteLine("Clients disconnected.");
            }
        }
    }
}