using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{

    public partial class Form1 : Form
    {
        private readonly string newline = "\r\n";

        public Form1()
        {
            InitializeComponent();
        }

        public class Car
        {
            public string Model { get; set; }
            public int HorsePower { get; set; }

            public Car(string model, int hp)
            {
                Model = model;
                HorsePower = hp;
            }

            public virtual string Action()
            {
                return $"{Model} рухається дорогою з потужністю {HorsePower} к.с.";
            }
        }

        public class SportCar : Car
        {
            public int MaxSpeed { get; set; }

            public SportCar(string model, int hp, int maxSpeed)
                : base(model, hp)
            {
                MaxSpeed = maxSpeed;
            }

            public override string Action()
            {
                return $"Спорткар {Model} з потужністю {HorsePower} к.с. розганяється до {MaxSpeed} км/год.";
            }
        }

        public class Truck : Car
        {
            public int LoadCapacity { get; set; } // кг

            public Truck(string model, int hp, int loadCapacity)
                : base(model, hp)
            {
                LoadCapacity = loadCapacity;
            }

            public override string Action()
            {
                return $"Вантажівка {Model} може перевозити до {LoadCapacity} кг вантажу, маючи {HorsePower} к.с.";
            }
        }

        public class ElectricCar : Car
        {
            public int Battery { get; set; } // kWh

            public ElectricCar(string model, int hp, int battery)
                : base(model, hp)
            {
                Battery = battery;
            }

            public override string Action()
            {
                return $"Електромобіль {Model} (акумулятор {Battery} кВт·год) їде тихо та економічно при {HorsePower} к.с.";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string planText = "Планується зробити:" + newline;
            planText += "1. Створити об'єкти класів SportCar, Truck і ElectricCar." + newline;
            planText += "2. Викликати метод Action() для кожної машини." + newline;
            planText += "3. Вивести результати." + newline;

            string resultText = "Результат роботи:" + newline;

            Car[] cars =
            {
                new SportCar("Porsche 911 Turbo", 580, 330),
                new Truck("Volvo FH16", 750, 25000),
                new ElectricCar("Tesla Model S", 670, 100)
            };

            int i = 1;
            foreach (var c in cars)
            {
                resultText += i.ToString() + ". " + c.Action() + newline;
                i++;
            }

            label1.Text = planText;
            label2.Text = resultText;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
