class Program
{
    public class Product()
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public string Category { get; set; } = "";
    }

    public class ProductDto
    {
        public string ProductName { get; set; } = "";
        public decimal ProductPrice { get; set; }
        public string Category { get; set; } = "";
    }

    static void Main(string[] args)
    {
        
        
        //LINQ, 1 trong những công cụ mạnh mẽ nhất của C# để xử lý dữ liệu
            //phần core, cái này mà ko bt là ko làm .NET đc
            
        //LINQ (language Integrated Query) là 1 phần của .NET Frammework,
        //cung cấp một cách tiếp cận mạnh mẽ và 
        //linh hoạt để truy vấn và thao tác dữ liệu từ
        //nhiều nguồn khác nhau như (collection, DB, XML, ...)
        //bằng cách sử dụng cú pháp giống như SQL nhưng tích hợp trực tiếp
        //vào ngôn ngữ lập trình C#
        
        /*
         * Trước đây khi chưa có LINQ:
         *  - Muốn query db => Viết SQL (SELECT * FROM)
         *  - Muốn lọc 1 danh sách -> Thì viết dòng For - Sau đó If Else để lấy ra
         *  - Với mỗi nguồn dữ liệu, phải sử dụng những cách riêng biệt khác nhau
         *
         * Sau khi có LINQ
         *  - Viết truy vấn db bằng cú pháp (ngôn ngữ) C#
         *  - Viết 1 kiểu thôi, nhưng mà kiểu này có thể truy vấn từ nhiều nguồn
         * (SQL, Collections)
         */

        List<int> list = [1, 2, 3, 4, 5];
        List<int> listResult = []; //Lấy ra mảng các số chẵn
        
        //Trc khi sử dụng LINQ
        // foreach (var item in list)
        // {
        //     if (item % 2 == 0)
        //     {
        //         listResult.Add(item);
        //     }
        // }
        //
        // foreach (var item in listResult)
        // {
        //     Console.WriteLine(item);
        // }
        
        //Sau khi sử dụng LINQ
        Console.WriteLine("Sử dụng LINQ: ");
        listResult = list.Where(x => x % 2 == 0).ToList();
        foreach (var item in listResult)
        {
            Console.WriteLine(item);
        }
        
        //LINQ có 2 dạng chính; LINQ to Object, LINQ to SQL
        //LINQ to Object:
            //Dùng để query các Collection: List, Array, Dictionary,...
            //listResult = list.Where(x => x % 2 == 0).ToList();
            
        //LINQ to SQL: 
            //LINQ + Entity Frammework kết hợp lại để query DB
            //Giúp người dùng có thể truy vấn dữ liệu bằng ngôn ngữ C#
            //Khi mình viết code C#, EF sẽ convert code C# sang SQL giúp mình
            //Ví dụ: _dbContext.Users.Where(x => x.FirstName.Contains("abc"))
            //Viết câu lệnh SQL tìm nhưng User có FirstName chứa chữ abc
            //select * from Users where FirstName LIKE "%abc%"
        
        //Các lợi ích của viết LINQ:
            //Dễ đọc, dễ hiểu, viết 1 kiểu nhưng mà kiểu này có thể 
                //TRUY VẤN TỪ NHIỀU NGUỒN
            //Dễ dàng trong việc phát triển, ko truy vấn sai
                //Khi mình viết SQL, thì nó là string
                    //CÓ THỂ SAI CHÍNH TẢ(sai tên cột, tên table)
                //Còn khi mình viết bằng code, thì các cột là các field trong class
                    //Chỉ việc chấm ra xài tôi, kko cần care chính tả
                //Trong LINQ muốn truy vấn theo điều kiện nào thì chấm ra xài thôi
                
        //Có 2 trường phái viết LINQ
        /*
         * 1. LINQ Query Syntax (Cú pháp truy vấn)
         *      Kiểu này thì nó giống hệt SQL, nhưng viết trong C#
         * var result = from p in product where p.Name.Contain("abc")
         * 2. LINQ Method Syntax (cú pháp truy vấn)
         *      var result = product.Where(p.Name.Contain("abc"));
         */
        
        //Deferred Execution(Lazy Loading) và Immediate Execution (Eager Loading)
        
        /*
         * Deferred Execution(Lazy Loading)
         *  - LinQ sẽ ko chạy ngay khi bạn vừa viết xong
         *  - Nó chỉ hỗ trợ xây dụng 1 biểu thức (Expression) - 1 Bảng Kế Hoạch
         *  - Và chờ đến khi bạn duyệt (Interate) thì nó mới thực thi bảng kế hoạch.
         *      + Từ duyệt (Interate) này thể hiện ở những chổ nào, For, ForEach
         */

        List<int> demoDeferrendExecution = [1, 2, 3, 4, 5];
        var filter = demoDeferrendExecution.Where(item => item % 2 == 0);
        Console.WriteLine("--------------------");
        demoDeferrendExecution.Add(6);
        // foreach (var item in filter)
        // {
        //     Console.WriteLine(item);
        // }
        //2, 4, 6
        // filters nó là 1 bảng kế hoạch, chờ đợi để đc duyệt và trả ra kết quả
        // Còn đối với tương tác DB, thì nó đc coi như 1 câu
            //Query nóng hổi, vừa đc viết ra, nhưng chưa được thực thi
            
        //Tại sao mình lại Defered vậy. Trả lời, khi mà nó còn là 1 bảng kế hoạch
            //thì mình vẫn còn có thể chỉnh sửa lại nhiều lần
            
        /*
         * var query = User.Where(x => x.FirstName.Contains("abc"));
         *
         * Lồng thêm điều kiện
         * query = query.Where(x => x.Age > 10);
         *
         * Và sẽ apply thêm nhiều thứ khác nữa... Sau này sẽ biết!
         * 
         * /*
         * Deferred Query Operators phổ biến
         * - Where //Truy vấn điều kiện
         * - Select //Truy vấn để lấy ra 1 kiểu dữ liệu khác (Projection)
         * - OrderBy, OrderByDescending // Sắp xếp thứ tự của dữ liệu
         * - GroupBy //Nhóm dữ liệu theo 1 tiêu chí nào đó
         * - Join //Kết hợp dữ liệu từ 2 nguồn khác nhau
         * - Skip, SkipWhile //Bỏ qua
         * - Take, TakeWhile //Lấy
         * - Giải thích phần phân trang
         * - Distinct
         *
         * -> Mấy thằng trên trả về IEnumerable hoặc IQueryable // Trong tương lai sẽ biết
         * /
         */
        /*
         * Immediate Execution (Eager Loading)
         * - Query trả ra kết quả ngay lập tức khi gọi phương thức
         *
         * Chỉ có ít số ít các phương thức sẽ kích hoạt việc thực thi Query
         * ToList(), ToArray(), ToDictionary(), Count(), ... Trả ra 1 collection hoặc 1 giá trị (Count) ngay lập tức
         * FirstOrDefault(), First(), SingleOrDefault(), Single(), ... Trả ra phần tử đầu tiên
         */
        
        // List<int> demoDeferrendExecutionV2 = [1, 2, 3, 4, 5];
        // var filterV2 = demoDeferrendExecution.Where(item => item % 2 == 0).ToList();
        
        List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "iPhone 15", Price = 25000, Category = "Điện thoại" },
            new Product { Id = 2, Name = "Samsung S24", Price = 22000, Category = "Điện thoại" },
            new Product { Id = 3, Name = "MacBook Air", Price = 32000, Category = "Laptop" },
            new Product { Id = 4, Name = "Dell XPS", Price = 28000, Category = "Laptop" },
            new Product { Id = 5, Name = "AirPods Pro", Price = 6500, Category = "Phụ kiện" },
            new Product { Id = 6, Name = "Galaxy Buds", Price = 4500, Category = "Phụ kiện" }
        };
        
        //Where, Dùng để truy vấn dữ liệu giống như if
            //Lấy ra sản phẩm nào có category là Điện thoại
            var phoneList = products.Where(p => p.Category == "Điện thoại").ToList();
            
            //Lấy ra sản phẩm có giá trị lớn hơn 20000
            var phoneListV2 = products.Where(p => p.Price > 20000).ToList();
            
            //Lấy ra sản phẩm có category là Điện thoại và có giá lớn hơn 20000
            var phoneListV3 = products.Where(p => p.Category == "Điện thoại"
                                            && p.Price > 20000).ToList();
            
            //Lấy ra sản phẩm có category là Điện thoại hoặc có giá lớn hơn 20000
            var phoneListV4 = products.Where(p => p.Category == "Điện thoại"
                                                  || p.Price > 20000).ToList();
    }
}
