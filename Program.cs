using DesafioPOO.Models;

// TODO: Realizar os testes com as classes Nokia e Iphone
Console.WriteLine("Smartphone Nokia:");
Smartphone nokia = new Nokia("99999999999", "Nokia 1.0", "1594632587", 16);
nokia.Ligar();
nokia.InstalarAplicativo("Whatsapp");

Console.WriteLine("Smartphone Nokia:");
Smartphone iphone = new Iphone("99999999999", "Iphone 1.0", "1594646547", 8);
iphone.ReceberLigacao();
iphone.InstalarAplicativo("Telegram");
