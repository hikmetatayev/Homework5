using System;
using System.Collections.Generic;

namespace Homework5
{
   
   class Animal
    {
        public string Nickname { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public int Energy { get; set; }
        public decimal Price { get; set; }
        public int MealQuantity { get; set; }   

        public int TotalMealsEaten { get; set; } = 0;

        public Animal(string nickname, int age, string gender, int energy, decimal price, int mealQuantity)
        {
            Nickname = nickname;
            Age = age;
            Gender = gender;
            Energy = energy;
            Price = price;
            MealQuantity = mealQuantity;
        }

        public virtual void Eat()
        {
            Energy += 10;
            Price += 0.5m;     
            if (Price < 0) Price = 0;

            TotalMealsEaten++;
        }

        public virtual void Sleep()
        {
            Energy += 15;
        }

        public virtual void Play()
        {
            Energy -= 10;
            if (Energy < 0) Energy = 0;
        }
    }

   
    class Cat : Animal
    {
        public Cat(string nickname, int age, string gender, int energy, decimal price, int mealQuantity)
            : base(nickname, age, gender, energy, price, mealQuantity) { }

        public override void Eat()
        {
            Energy += 15;
            Price += 1m;
            if (Price < 0) Price = 0;
            TotalMealsEaten++;
        }

        override public void Play()
        {
            Energy -= 15;
            if (Energy <= 0) {
                Energy = 0; 
                this.Sleep();
            }
        }
    }

    class Dog : Animal
    {
        public Dog(string nickname, int age, string gender, int energy, decimal price, int mealQuantity)
            : base(nickname, age, gender, energy, price, mealQuantity) { }
    }

    class Bird : Animal
    {
        public Bird(string nickname, int age, string gender, int energy, decimal price, int mealQuantity)
            : base(nickname, age, gender, energy, price, mealQuantity) { }
    }

    class Fish : Animal
    {
        public Fish(string nickname, int age, string gender, int energy, decimal price, int mealQuantity)
            : base(nickname, age, gender, energy, price, mealQuantity) { }
    }

    class PetShop
    {
        public List<Animal> Animals { get; set; } = new List<Animal>();

        public void AddAnimal(Animal animal)
        {
            Animals.Add(animal);
        }

        public void RemoveByNickname(string nickname)
        {
            Animals.RemoveAll(a => a.Nickname == nickname);
        }

        public int GetTotalMeals()
        {
            int total = 0;

            foreach (Animal a in Animals)
            {
                total += a.TotalMealsEaten;
            }

            return total;
        }


        public decimal GetTotalPrice()
        {
            decimal total = 0;

            foreach (Animal a in Animals)
            {
                total += a.Price;
            }

            return total;
        }


        public decimal GetTotalPriceOfCats()
        {
            decimal total = 0;

            foreach (Animal a in Animals)
            {
                if (a is Cat)
                {
                    total += a.Price;
                }
            }

            return total;
        }
    }

  
    class Program
    {
        static void Main(string[] args)
        {
            PetShop shop = new PetShop();

            shop.AddAnimal(new Cat("Mia", 2, "Female", 50, 30m, 2));
            shop.AddAnimal(new Dog("Max", 3, "Male", 60, 40m, 3));
            shop.AddAnimal(new Bird("Rio", 1, "Male", 40, 15m, 1));

         
            shop.Animals[0].Eat();
            shop.Animals[0].Play();
            shop.Animals[1].Sleep();
            shop.Animals[2].Eat();

         
            Console.WriteLine("Animals in PetShop:");
            foreach (var a in shop.Animals)
            {
                Console.WriteLine($"{a.Nickname} | Energy: {a.Energy} | Price: {a.Price} | Meals: {a.TotalMealsEaten}");
            }

            Console.WriteLine($"\nTotal meals eaten: {shop.GetTotalMeals()}");
            Console.WriteLine($"Total price of animals: {shop.GetTotalPrice()}");

            Console.ReadLine();
        }
    }
}
