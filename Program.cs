using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CamputerClub
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ComputerClub computerClub = new ComputerClub(8);

            computerClub.Work();
        }
    }

    class ComputerClub
    {
        private int _money = 0;
        private List<Computer> _computers = new List<Computer>();
        private Queue<Client> _clients = new Queue<Client>();

        public ComputerClub(int computersCount)
        {
            Random random = new Random();

            for (int i = 0; i < computersCount; i++)
            {
                _computers.Add(new Computer(random.Next(5, 10)));
            }

            CreatNewClients(25, random);
        }

        public void CreatNewClients(int count, Random random)
        {
            for (int i = 0; i < count; i++)
            {
                _clients.Enqueue(new Client(random.Next(100, 250), random));
            }
        }

        public void Work()
        {
            while (_clients.Count > 0)
            {
                Console.WriteLine("Мы приветствуем вас в системе управления компьютерным клубом, на данный момент открыты следующие столы:\n");
                
                for (int i = 0; i < _computers.Count; i++)
                {
                    Console.Write("Компьютер " + (i + 1));
                    _computers[i].ShowState();
                }

                Console.WriteLine($"\nБаланс клуба на данный момент составляет {_money} руб.\n");
                Console.Write("К вам пришел новый клиент, выберите за какой стол его следует посадить: ");
                string enterComputer = Console.ReadLine();

                if (int.TryParse(enterComputer, out int numberComputer))
                {
                    if (numberComputer > 0 && numberComputer <= _computers.Count)
                    {
                        if (!_computers[numberComputer - 1].IsTaken)
                        {
                            if (_clients.Peek().EnoughMoney(_computers[numberComputer - 1].PrisePerMinute))
                            {
                                _money += _clients.Peek().PayComputer(_computers[numberComputer - 1].PrisePerMinute);
                                _computers[numberComputer - 1].BecomeTaken(_clients.Dequeue());
                                Console.WriteLine("Клиент пересчитал деньги, расплатился и сел за компьютер " + numberComputer);

                            }
                            else
                            {
                                Console.WriteLine("Клиенту не хватило денег!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Компьютер занят!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("У вас нет такого компьютера!");
                    }
                }
                else
                {
                    Console.WriteLine("Вы сами не знаете за какой компьютер, посадить клиента!");
                }

                for (int i = 0; i < _computers.Count; i++)
                {
                    _computers[i].SpendOneMinute();
                }

                Console.WriteLine("Что бы перейти к следующему клиенту, нажмите любую клавишу.");
                Console.ReadKey();
                Console.Clear();
            }
        }

    }

    class Computer
    {
        private Client _client;
        private int _minutesRemaining;
        public bool IsTaken
        {
            get
            {
                return _minutesRemaining > 0;
            }
        }

        public int PrisePerMinute { get; private set; }

        public Computer(int prisePerMinute)
        {
            PrisePerMinute = prisePerMinute;
        }

        public void BecomeTaken(Client client)
        {
            _client = client;
            _minutesRemaining = _client.DisiredMinutes;
        }

        public void BecomeEmpty(bool isTaken)
        {
            _client = null;
        }

        public void SpendOneMinute()
        {
            _minutesRemaining--;
        }

        public void ShowState()
        {
            if (IsTaken)
            {
                Console.WriteLine(" занят, осталось минут: " + _minutesRemaining);
            }
            else
            {
                Console.WriteLine(" свободен, цена за минуту: " + PrisePerMinute);
            }
        }
    }

    class Client
    {
        private int _money;

        public int DisiredMinutes { get; private set; }

        public Client(int money, Random random)
        {
            _money = money;
            DisiredMinutes = random.Next(10, 30);
        }

        public bool EnoughMoney(int prisePerMinet)
        {
            return DisiredMinutes * prisePerMinet <= _money;
        }

        public int PayComputer(int prisePerMinet)
        {
            _money -= DisiredMinutes * prisePerMinet;
            return DisiredMinutes * prisePerMinet;
        }

    }
}
