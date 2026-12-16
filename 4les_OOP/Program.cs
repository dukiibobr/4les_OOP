//class work
//Point p = new Point(2,5);
//p.print();

//Console.WriteLine(p);

//p.setX(20);
//p.print();
//Console.WriteLine(p.getX());
//Console.WriteLine(p.X);

//p.X = 100;

//p.Salary = 100;
//Console.WriteLine(p.Salary);



//====dz


using System.Drawing;

Freezer f=new Freezer(1,1,1,"hp","blue");
Freezer f2=new Freezer(1,1,1);
Freezer f3=new Freezer();
f2.print();



Freezer[] freez = new Freezer[6];
freez[0] = new Freezer(2, 2, 2, "lg", "red");
freez[1] = new Freezer(3, 2, 2, "hp", "blue");
freez[2] = new Freezer(2, 3, 2, "regv", "white");
freez[3] = new Freezer(2, 2, 3, ",yjk", "yellow");
freez[4] = new Freezer(3, 3, 2, "fewq   ", "green");
freez[5] = new Freezer(2, 3, 3, "rth", "black");


foreach (Freezer fr in freez)
{
    Console.WriteLine(fr);
}

//-=-=-=-=-=-=-=-=-=-=-=-=main=-=-=-=-=-=-=-=-=

//dz



partial class Freezer//ctors
{
    private int width;
    private int height;
    private int depth;
    private string firm;
    private string color;

    private static int maxTemp;
    private static int minTemp;

    static Freezer()
    {
        maxTemp = 10;
        minTemp = -10;
    }


    public Freezer() : this(0, 0, 0, "-", "-"){}
    public Freezer(int w, int h, int d):this(w,h,d,"-","-"){}
    public Freezer(int w, int h, int d, string f, string c)
    {
        Width = w;
        Height = h;
        Depth = d;
        Firm = f;
        Color = c;
    }
}


partial class Freezer//properties
{
    public int Width
    {
        get { return width; }
        set
        {
            if (value > 0)
                width = value;

            else
                width = 1;
        }
    }

    public int Height
    {
        get { return height; }
        set
        {
            if (value > 0)
                height = value;

            else
                height = 1;
        }
    }
    public int Depth
    {
        get { return depth; }
        set
        {
            if (value > 0)
                depth = value;

            else
                depth = 1;
        }
    }

    public string Firm { get; set; }
    public string Color { get; set; }
}
partial class Freezer//methods
{
    public void print()
    {
        Console.WriteLine($"height: {height}, width: {width}, depth: {depth},firm: {Firm}, color: {Color}");
    }
    public override string ToString()
    {
        return $"height: {height}, width: {width}, depth: {depth},firm: {Firm}, color: {Color}";
    }




   
}










//class
//class MyClass//public,internal,protected internal
//{
//    private int num;
//    private string name;
//    private const double pi = 3.14;
//    private readonly int id = 10;//cant change


//    public MyClass()//construc
//    {
//        id = 100;
//    }
//    //void setId(int id)
//    //{
//    //    this.id = id;
//    //}
//}


//class Derived:MyClass//without public
//{

//}








//partial class Point {
//    public void setX(int newX)
//    {
//        if (newX > 0)
//            this.x = newX;
//        else
//            this.x = 0;
//    }
//    public void setY(int newY)
//    {
//        if (newY > 0)
//            this.y = newY;
//        else
//            this.y = 0;
//    }

//    public int getX()
//    {
//        return x;
//    }
//    public int getY()
//    {
//        return y;
//    }
//}




//partial class Point
//{
//    public void print()
//    {
//        Console.WriteLine($"x: {x}.y: {y}");
//        Console.WriteLine(count);
//    }
//    public override string ToString()
//    {
//        return $"x: {x}.y: {y}";
//    }
//}




//partial class Point
//{
//    private int x;
//    private int y;

//    public Point() : this(0, 0) { }

//    public Point(int x, int y)
//    {
//        X = x;
//        setY(y);
//    }

//    public string Type { get; } = "2d point";//readonly


//    static int count=0;
//    //static Point()
//    //{
//    //    count= 0;
//    //}

//    //properties
//    public int X{
//        get { return x; }
//        set
//        {
//            if (value > 0)
//                this.x = value;//value is built in
//            else
//                this.x = 0;
//        }
//    }

//    public int Y{
//        get { return y; }
//        set
//        {
//            if (value > 0)
//                this.y = value;//value is built in
//            else
//                this.y = 0;
//        }
//    }

//    private string name;

//    //public string Name
//    //{
//    //    get { return name; }
//    //    set { name = value; }//worse
//    //}

//    private decimal salary;

//    public decimal Salary
//    {
//        get { return salary; }
//        set
//        {
//            salary = value;
//        if (value > 0)
//                salary= value;
//        else { salary= 0; }
//        }
//    }


//    public string Name { get; set; }//better





//}

//=-=----=--=-=-=-=-=-=DZ-=-=-=-=-=-=-=-