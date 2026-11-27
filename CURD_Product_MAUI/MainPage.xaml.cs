using CURD_Product_MAUI.Services;
using ProductShared;

namespace CURD_Product_MAUI
{
    public partial class MainPage : ContentPage
    {
        private readonly ProductService _productService;
        private Product? _editingProduct = null;

        public MainPage()
        {
            InitializeComponent();
            _productService = new ProductService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProducts();
        }

        private async Task LoadProducts()
        {
            try
            {
                var products = await _productService.GetProductsAsync();
                ProductsCollection.ItemsSource = products;
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync("Lỗi", $"Không thể tải dữ liệu: {ex.Message}", "OK");
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text) || !decimal.TryParse(PriceEntry.Text, out decimal price))
            {
                await DisplayAlertAsync("Cảnh báo", "Vui lòng nhập tên và giá hợp lệ", "OK");
                return;
            }

            if (_editingProduct == null)
            {
                // CREATE
                var newProduct = new Product
                {
                    Name = NameEntry.Text,
                    Price = price,
                    Description = DescEntry.Text
                };
                await _productService.AddProductAsync(newProduct);
            }
            else
            {
                // UPDATE
                _editingProduct.Name = NameEntry.Text;
                _editingProduct.Price = price;
                _editingProduct.Description = DescEntry.Text;
                await _productService.UpdateProductAsync(_editingProduct);
                ResetForm();
            }

            ClearInputs();
            await LoadProducts();
        }

        private void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product product)
            {
                _editingProduct = product;
                NameEntry.Text = product.Name;
                PriceEntry.Text = product.Price.ToString();
                DescEntry.Text = product.Description;

                SaveButton.Text = "Cập nhật";
                CancelButton.IsVisible = true;
            }
        }

        private void OnCancelEditClicked(object sender, EventArgs e)
        {
            ResetForm();
            ClearInputs();
        }

        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.CommandParameter is Product product)
            {
                bool confirm = await DisplayAlert("Xác nhận", $"Xóa sản phẩm '{product.Name}'?", "Có", "Không");
                if (confirm)
                {
                    await _productService.DeleteProductAsync(product.Id);
                    await LoadProducts();
                }
            }
        }

        private void ResetForm()
        {
            _editingProduct = null;
            SaveButton.Text = "Thêm mới";
            CancelButton.IsVisible = false;
        }

        private void ClearInputs()
        {
            NameEntry.Text = string.Empty;
            PriceEntry.Text = string.Empty;
            DescEntry.Text = string.Empty;
        }
    }
}
