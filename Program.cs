using DesafioPOO.Models;

Console.WriteLine("Smartphone Nokia");
Smartphone nokia = new Nokia("123456789", "Nokia 3310", "123456789012345", 16);
nokia.Ligar();
nokia.InstalarAplicativo("Snake");

Console.WriteLine("Smartphone Iphone");
Smartphone iphone = new Iphone("987654321", "iPhone 13", "987654321098765", 128);
iphone.Ligar();
iphone.InstalarAplicativo("Safari");