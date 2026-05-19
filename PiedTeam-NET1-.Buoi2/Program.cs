namespace  PiedTeam_NET1_2.Buoi1
{
    class Program
    {
        static void Main(string[] args)
        {
            //Có bao nhiêu kiểu dữ liệu khi mà chúng ta học lập trình
            // Primitive và Object
            
            // Value Type (Primitive) và Reference Type (Object)

            int a = 3;
            int b = 2;
            int c = a + b;
            
            Console.WriteLine("Hello World!");
            Console.WriteLine(c);
            
            //khi mà 1 biến được khởi tạo thì nó đề cập đến 2 vùng nhớ, STACK và HEAP
            //sẽ giảng kĩ hơn ở bên dưới
            
            //Reference Type(giá trị mặc định ban đầu là null)
                //String
                //Array
                //Class: Student, Person,...
                //Interface
                
            //Class và Object khác nhau chỗ nào
            //Object là 1 THỂ HIỆN của 1 class (Instance), ví dụ khi nhắc tới class học sinh,
            //thì nó là 1 bản thiết kế, còn khi nhắc tới 1 học sinh cụ thể như An, thì nó
                //là 1 object của CLASS HỌC SINH
                //thì chúng ta sẽ có các THỂ HIỆN như là: Học sinh Tân, Học sinh Bình, Học sinh Khoa
                //Class có thể coi như là 1 cái khuôn,
                    //cái khuôn này bên trong có thuốc tính phương thức...
                    
            //Khi lưu ValueType thì có mấy vùng nhớ được sử dụng.
            int d = 3; //Biến d là 1 bến cục bộ, nó đc lưu ở STACK
            //HEAP là vùng nhớ chứa Object
            
            //Theo mọi người 1 biến có kiểu là ValueType có đc tồn tại trong HEAP không?
            //=> CÓ, khi khai báo 1 field có kiểu là Value Type nằm trong class
            
            // Class Student
            // {
            //     Name
            //     int Age(khi khai báo trong class thì sẽ đc nằm trong HEAP)
            // }
            //
            // Student tan = new Student();
            //khi tạo như vậy nó sẽ lưu trong 2 vùng nhớ STACK và HEAP
            //tan sẽ được lưu vô STACK và đó là địa chỉ, bên HEAP sẽ tạo ra 1 bộ nhớ(vùng object) và tan bên STACK sẽ trỏ qua HEAP
            // Student p1 = new Student();
            // Student p2 = p1; 
            
            //P1 và P2 sẽ nằm trong Stack và cùng trỏ tới vùng object nằm trên HEAP
            
            //Mọi người hiểu như thế nào về Static?
                //Static là 1 vùng nhớ đặc biệt, nằm riêng biệt so với STACK và HEAP
                //Là 1 vùng nhớ xài chung, đc cấp phát và tồn tại suốt vòng đời của app
                
            //Tranditional Style
            Console.WriteLine("Num b:"+ b);
            Console.WriteLine("Num a:"+ a);
            
            //Modern Style - INTERPOLATION
            Console.WriteLine($"Num a: {0}", a);
            Console.WriteLine($"Num b: {0}", b);
            Console.WriteLine($"Num a: {0}", $"Num b: {0}", a, b);
            
            //FUNCTION - METHOD
            //Có 4 kiểu hàm
            
            //Pass by Value
            static void PassByValue(int a)
            {
                //Thằng a chỉ mượn giá trị của x, a chỉ tồn tại trong cái hàm này thôi
                //Biến cục bộ
                a = 100;
                Console.WriteLine(a);
            }

            int x = 1;//x không thay đổi
            PassByValue(x);
            Console.WriteLine(x);  
            
            //Pass by Reference (out, ref)
            //C# nó cung cấp thêm 2 món lạ liên quan đến tham số của hàm
            //Tham số truyền vào là 1 con trỏ
            //out: trả ra giá trị thông qua biến out
            //ref: truyền vào 1 biến có sẵn, hàm có thể thay đổi giá trị của biến đó
            //2 thằng này giúp mở rộng việc trả về của 1 hàm
            
            //Ref là cái gì
                //nó giống như là con trỏ trong C
                //Truyền bản gốc vào hàm
                //Thay đổi ở ngoài thì bên trong hàm cũng thay đổi và ngược lại
                //Khi chơi với biến ref thì
                    //bắt buộc phải có cái biến đó trước khi truyền vào (Phải khai báo giá trị)
            //ref thì mình quan tâm giá trị ban đầu có bị thay đổi hay không

                    static void PassbyRef(ref int a)
                    {
                        a = 100;
                    }
                    
                    int m = 10;
                    Console.WriteLine("Before PassbyRef, m = " + m);
                    PassbyRef(ref m);
                    Console.WriteLine("After PassbyRef, m = " + m); 
                    
            //Out
            //Khi chơi với out là bắt buộc bên trong phải sửa lại tham số
                //sửa lại giá trị của biến out
            //Tôi hứa sẽ trả lại bạn 1 con số
            //out thì tương thị như return nhưng mà có thể trả đc nhiều kết quả, chỉ quan tâm kết quả nhận được
            
            // static void PassbyOut(out int a)
            // {
            //     a = 100;
            // }
            //
            // int n = 10;
            // PassbyOut(out n);
            // Console.WriteLine("After PassbyOut, n = " + n); 
            
            //Viết hàm tính tổng của các số từ 1 -> n. Cấm dùng 
                //return nhưng mà vẫn lấy đc giá trị sau khi tính tổng
                
                //out đc nhiều lần nên trả đc nhiều kết quả
                static void TotalCount(out int sum, int n) //out int m)
                {
                    sum = 0;
                    for (int i = 1; i <= n; i++)
                    {
                        sum += i;
                    }
                }

                //chỉ trả ra đc 1 kết quả
                static int TotalCountV2(int n)
                {
                    return 1;
                }
                
                int sum = 0;
                TotalCount(out sum, 10);
                Console.WriteLine("Total count from 1 to 10 = " + sum);
                
                //Viết 1 hàm tính tổng các số chẵn và tổng số lượng các số chẫn từ 1 đến n và cấm dùng return
                //vẫn lấy được 2 kết quả
                
                static void sumA(out int sumEven, out int sum1, int e)
                {
                    sumEven = 0;
                    sum1 = 0;
                    for (int i = 1; i <= e; i++)
                    {
                        if (i % 2 == 0)
                        {
                            sumEven += i;
                            sum1++;
                        }
                    }
                }

                int sum1 = 0;
                int sumEven = 0;
                sumA(out sumEven, out sum1, 10);
                Console.WriteLine(sumEven);
                Console.WriteLine(sum1);
                
        }
    }
};

