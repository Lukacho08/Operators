using Operators;

Temperature temp = new Temperature(30);

Fahrenheit f = temp;

double temp_ = (double)temp;
Console.WriteLine(temp_);
Console.WriteLine();
Console.WriteLine(f.Degrees);


//box

Box b1 = new Box(30);
Box b2 = new Box(15);

Box sum = b1 + b2;   // + 
Box diff = b1 - b2; // -
bool TrueOrFalse = sum == diff; // true or false

BoxCollection collection = new BoxCollection(2);
collection[0] = new Box(10);
collection[1] = new Box(30);

Box sumCol = collection[0] + collection[1];

Console.WriteLine();
Console.WriteLine(sumCol.Value);