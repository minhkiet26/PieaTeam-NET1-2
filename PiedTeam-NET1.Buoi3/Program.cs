class Program
{
    public class Student
    {
        // Instance Variable - BIẾN MÀ DÙNG ĐỂ LƯU INFO CỦA 1 OBJECT

        // BACKED-FIELD, DATA FIELD - BIẾN MÀ DÙNG ĐỂ LƯU INFO CỦA 1 OBJECT (Tên gọi của C#)

        // Nếu ko ghi public, private (ko khai báo access modifier) thì mặc định là Priver
        // private string _id = "123";
        
        //DEFAULT VALUE
        //Khi mà mình khởi tạo 1 field mà ko gán gì cả thì field đó sẽ có 1 giá trị mặc định
        //string: null
        //int: 0
        //bool: false
        //object: null
        //array: null\
        
        // Constructor - KHỞI TẠO OBJECT
        // Khi có nhiều Constructor cùng tên mà khác tham số. Gọi là Overloading
        // private int _id;
        // private string _name;
        // private int _yob;
        // public Student(int id, string name, int yob)
        // {
        //     _id = id;
        //     _name = name;
        //     _yob = yob;
        // }
        //
        // public Student(int id, int yob)
        // {
        //     _id = id;
        //     _yob = 10;
        // }
        
        //Empty Constructor
        //là Constructor đc tạo tự động theo mỗi class
        // public Student()
        // {
        //     
        // }
        
        //GET A DATA FIELD
        //Tranditional (Truyền thống) Style
        // public string GetName()
        // {
        //     //Mặc dù _name private nhưng vì ở trong phạm vi class, thì chúng ta vẫn lấy đc
        //     return _name;
        // }
        //
        // public void SetName(string name)
        // {
        //     _name = name;
        // }
        
        // .NET cũng cung cấp 1 cái giúp viết hàm tiện hơn - Expression Body
            //Khi body của 1 hàm, chỉ có 1 câu lệnh duy nhật, thì mình có thể viết gọn như sau:
        // public string GetNameV2() => _name; 
        // public void SetNameV2(string name) => _name = name;
        
        private static int Id { set; get; }
        private  string Name { set; get; }
        private  int Yob { set; get; }

        public Student(int id, string name, int yob)
        {
            Id = id;
            Name = name;
            Yob = yob;
        }
        
        public void ShowProfide() => Console.WriteLine($"{Id} - {Name} - {Yob}");
        //Khi mà viết private string Id { set; get; } nó sẽ làm
        //private string _id;
        //nó sẽ viết 2 hàm get set bên dưới
        private string _id;
    }

    static void Main(string[] args)
    {
         // 4 tính chất cơ bản của OOP
         //    1. Encapsulation (Đóng gói)
         //        Đóng gói những thuốc tính, method và 1 class hoành chỉnh, 1 cái khuôn
         //        Cung cấp khả năng modularity (Mô đun hóa, chia nhỏ ra, dễ quản lý)
         //        Bảo vệ tính toàn vẹn của dữ liệu -> Chỉ có thể truy cập thông
         //                qua các Accsess Modifier(public, private, protected)
         //                Hoặc là các hàm GET/SET
         //    
         //    2. Inheritance (Kế thừa)
         //         Đề cập đến khả năng kế thừa, tái sử dụng lại code cũ
         //        Khi class B kế thừa class A, thì class B sẽ chứa code riêng của nó,
         //            chứa cả code của class A. Code ở đây ;à Property và Method
         //        
         //    3. Polymorphism (Đa hình)
         //        Đề cập đến khả năng thể hiện các Class và Action theo nhiều cách khác nhau
         //        Ví dụ các Interface, Abstract Class, Class thông qua việc Interface,
         //            Hoặc Inheritance các, method (Overide | Overload)
         //        Mỗi class sẽ thể hiện bản sắc riêng (Implement Method) của nó khi kế thừa hoặc implement
         //        Tính Đa Hình này là 1 tính chất CỰC KỲ CỰC KỲ CỰC KỲ QUAN TRONG trong việc hình thành,
         //            1 công nghệ cốt lõi của .NET (Dependency Injection)
         //
         //    4. Abstraction (Trừu tượng)
         //        Biến những thứ phức tạp thành những thứ cơ bản mà không mất chất
         //        Ví dụ: 1 Học sinh thì có những tính chất mơ hồ như: tên, tuổi, năm sinh, các loại hành động
         //            như là học. Việc chơi như thế nào, học như thế nào, thì từ từ tính. Thì những thứ phức
         //            tạp ở đây là những hành động cụ thể như là chơi như thế nào, rõ ràng cụ thể hơn.
         //        Chung quy lại học sinh chỉ có những hành động đơn giản hơn như là Chơi và Học (Abstract Method)

         Student s1 = new Student(id: 123, name: "Kiet", yob: 2005);
         s1.ShowProfide();
         Student s2 = new Student(id: 124, name: "Tan", yob: 2005);
         s2.ShowProfide();
         
         
         //Định nghĩa thêm về Static
            //"Static giống như 1 thằng ngồi trên cao coi mấy thằng ở dưới đánh nhau"
            //Thằng nào là Static thì ra chiều khác ngồi (Vùng nhớ riêng)
            //Như v ID ngồi đây, Main Ngồi đây
            //Cái nào mà ăn theo Object thì ko nên sử dụng Static (Đã demo case s1 và s2)
                //Ví dụ: Tên người, tuổi, mã số mà ăn theo từng người -> NON -> Static
                
            //Khi nào ta dùng Static:
                //Các bộ đồ chơi (Các tool, hàm tái sử dụng)
                //Các hằng số,...
    }
}