using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ImageLearning.UI.ViewModels
{
    public class AboutViewModel : INotifyPropertyChanged
    {
        public string ApplicationName => "ImageLearning";

        public string Version => "Version 1.0.0";

        public string Description =>
            "ImageLearning là ứng dụng hỗ trợ học tập các thuật toán xử lý ảnh. " +
            "Phần mềm cho phép thực thi, quan sát từng bước và trực quan hóa các kỹ thuật như " +
            "lọc ảnh, tăng cường ảnh, phát hiện biên và phép toán hình thái học.";

        public string DeveloperInfo =>
            "• Dự án thực tập chuyên ngành Kỹ thuật phần mềm\n" +
            "• Trường: Đại học Ký thuật công nghiệp Thái nguyên\n" +
            "• Giảng viên hướng dẫn: ThS. Đặng Thị Hiên\n" +
            "• Sinh viên thực hiện: Lường Văn Hạnh\n" +
            "• Năm thực hiện: 2026";

        public string Copyright =>
            "© 2026 ImageLearning. All rights reserved.";

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}