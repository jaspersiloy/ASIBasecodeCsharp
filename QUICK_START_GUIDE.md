# 🚀 Quick Start Guide - ASI Basecode Product CRUD

## Step 1: Setup Database

### Option A: Using SQL Server Management Studio (SSMS)
1. Open **SQL Server Management Studio**
2. Connect to your SQL Server instance (localhost)
3. Open the file: `Database_Setup.sql`
4. Click **Execute** (or press F5)
5. Verify you see success messages

### Option B: Using Command Line (sqlcmd)
```bash
sqlcmd -S localhost -E -i "Database_Setup.sql"
```

### Option C: Using Azure Data Studio
1. Open **Azure Data Studio**
2. Connect to localhost
3. Open `Database_Setup.sql`
4. Click **Run**

## Step 2: Verify Database

After running the script, you should see:
- ✓ Database `AsiBasecodeDB` created
- ✓ `Users` table with 1 admin user
- ✓ `Products` table with 15 sample products

## Step 3: Run the Application

```bash
# Navigate to project directory
cd "ASI.Basecode.WebApp"

# Run the application
dotnet run
```

Or simply press **F5** in Visual Studio!

## Step 4: Login

1. Open browser and navigate to: `https://localhost:[port]`
2. Login with credentials:
   - **UserId**: `admin`
   - **Password**: `admin123`

## Step 5: Access Product Management

1. After login, look at the navigation menu in the header
2. Click on **"Products"** (with box icon 📦)
3. You should see the Product Management page with 15 sample products

## 🎯 Test the CRUD Operations

### ✅ Create (Add New Product)
1. Click **"Add New Product"** button
2. Fill in the form:
   - Product Code: `TEST001`
   - Product Name: `Test Product`
   - Description: `This is a test`
   - Price: `99.99`
   - Stock Quantity: `50`
   - Category: `Test`
3. Click **"Save Product"**
4. You should see a success notification

### 📖 Read (View Product)
1. Click the **eye icon** (👁️) on any product row
2. View the product details in read-only mode
3. Click **Cancel** to close

### ✏️ Update (Edit Product)
1. Click the **edit icon** (✏️) on any product row
2. Modify any field (e.g., change price to `129.99`)
3. Click **"Save Product"**
4. You should see a success notification
5. Verify the table updates automatically

### 🗑️ Delete (Remove Product)
1. Click the **trash icon** (🗑️) on any product row
2. Confirm deletion in the modal
3. Click **"Delete"**
4. You should see a success notification
5. The product disappears from the table

## 📊 What You'll See

### Product Management Page Features:
- 📋 **Responsive table** with all products
- ➕ **Add New Product** button (top right)
- 👁️ **View** button - See product details
- ✏️ **Edit** button - Modify product
- 🗑️ **Delete** button - Remove product
- 🔔 **Toast notifications** - Success/error messages
- ✅ **Form validation** - Real-time field validation
- 📱 **Mobile responsive** - Works on all devices

## 🐛 Troubleshooting

### Database Connection Error
If you see: `Cannot open database "AsiBasecodeDB"`

**Solution**: Run the `Database_Setup.sql` script first!

### Login Failed
If login doesn't work:
- **UserId**: `admin` (lowercase)
- **Password**: `admin123`
- Make sure Users table was created properly

### Port Already in Use
If you see port conflict:
```bash
# Kill the process and try again
netstat -ano | findstr :5000
taskkill /PID [process_id] /F
```

### Products Page Not Found
Make sure you:
1. Built the project successfully (`dotnet build`)
2. All files were created correctly
3. Logged in before accessing `/Product/Index`

## 📁 Files Created

### Database:
- ✅ `Database_Setup.sql` - Complete database setup script

### Data Layer (ASI.Basecode.Data):
- ✅ `Models/Product.cs`
- ✅ `Interfaces/IProductRepository.cs`
- ✅ `Repositories/ProductRepository.cs`
- ✅ `AsiBasecodeDbContext.cs` (modified)

### Services Layer (ASI.Basecode.Services):
- ✅ `ServiceModels/ProductViewModel.cs`
- ✅ `Interfaces/IProductService.cs`
- ✅ `Services/ProductService.cs`

### Web Layer (ASI.Basecode.WebApp):
- ✅ `Controllers/ProductController.cs`
- ✅ `Views/Product/Index.cshtml`
- ✅ `Startup.DI.cs` (modified)
- ✅ `Startup.AutoMapper.cs` (modified)
- ✅ `Views/Shared/_Header.cshtml` (modified)

## 🎓 Sample Data Included

The database setup includes 15 sample products across categories:
- 💻 **Electronics** (8 items) - Laptops, monitors, tablets, webcam
- 🖱️ **Accessories** (4 items) - Mice, keyboards
- 🪑 **Furniture** (3 items) - Chairs, desk
- 🎧 **Audio** (2 items) - Headphones, speakers

## 📚 Additional Documentation

For detailed technical documentation, see:
- `PRODUCT_CRUD_DOCUMENTATION.md` - Complete implementation details
- Architecture overview
- API endpoints
- Future enhancements

## 🎉 You're All Set!

Your Product CRUD system is now ready to use. Enjoy managing products! 🚀
