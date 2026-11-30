// Objects of both derived classes
Car car = new Car("Toyota", 180, 5);
Motorcycle bike = new Motorcycle("Yamaha", 150, false);

Console.WriteLine("----- Car -----");
car.Start();          // base class ko method
car.DisplayInfo();    // overridden method
car.Stop();           // base class ko method

Console.WriteLine();

Console.WriteLine("----- Motorcycle -----");
bike.Start();
bike.DisplayInfo();
bike.Stop();