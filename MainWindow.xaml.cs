using HelixToolkit.Wpf;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Simple3DEditor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<ShapeInfo> shapes = new List<ShapeInfo>();
        private int shapeCounter = 1;

        public MainWindow()
        {
            InitializeComponent();
            SetupEventHandlers();
        }

        private void SetupEventHandlers()
        {
            // Update UI when shape type changes
            rbCube.Checked += (s, e) => UpdateSizeControls();
            rbSphere.Checked += (s, e) => UpdateSizeControls();
            rbCylinder.Checked += (s, e) => UpdateSizeControls();
        }

        private void UpdateSizeControls()
        {
            if (rbCylinder.IsChecked == true)
            {
                lblHeight.Visibility = Visibility.Visible;
                txtHeight.Visibility = Visibility.Visible;
            }
            else
            {
                lblHeight.Visibility = Visibility.Collapsed;
                txtHeight.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnAddShape_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Parse input values
                double x = double.Parse(txtX.Text);
                double y = double.Parse(txtY.Text);
                double z = double.Parse(txtZ.Text);
                double size = double.Parse(txtSize.Text);

                // Get color
                Color color = GetSelectedColor();

                // Create shape based on selection
                ModelVisual3D shapeVisual = null;
                string shapeType = "";

                if (rbCube.IsChecked == true)
                {
                    shapeVisual = CreateCube(x, y, z, size, color);
                    shapeType = "Cube";
                }
                else if (rbSphere.IsChecked == true)
                {
                    shapeVisual = CreateSphere(x, y, z, size, color);
                    shapeType = "Sphere";
                }
                else if (rbCylinder.IsChecked == true)
                {
                    double height = double.Parse(txtHeight.Text);
                    shapeVisual = CreateCylinder(x, y, z, size, height, color);
                    shapeType = "Cylinder";
                }

                if (shapeVisual != null)
                {
                    // Add to viewport
                    viewport3D.Children.Add(shapeVisual);

                    // Store shape info
                    var shapeInfo = new ShapeInfo
                    {
                        Id = shapeCounter++,
                        Visual = shapeVisual,
                        Type = shapeType,
                        Position = new Point3D(x, y, z),
                        Color = color
                    };

                    shapes.Add(shapeInfo);
                    UpdateShapesList();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for coordinates and size.",
                    "Input Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating shape: {ex.Message}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private ModelVisual3D CreateCube(double x, double y, double z, double size, Color color)
        {
            var meshBuilder = new MeshBuilder();
            meshBuilder.AddBox(new Point3D(x, y, z), size, size, size);

            var geometry = meshBuilder.ToMesh();
            return CreateVisual3D(geometry, color);
        }

        private ModelVisual3D CreateSphere(double x, double y, double z, double radius, Color color)
        {
            var meshBuilder = new MeshBuilder();
            meshBuilder.AddSphere(new Point3D(x, y, z), radius);

            var geometry = meshBuilder.ToMesh();
            return CreateVisual3D(geometry, color);
        }

        private ModelVisual3D CreateCylinder(double x, double y, double z, double radius, double height, Color color)
        {
            var meshBuilder = new MeshBuilder();
            var point1 = new Point3D(x, y, z - height / 2);
            var point2 = new Point3D(x, y, z + height / 2);
            meshBuilder.AddCylinder(point1, point2, radius, 20);

            var geometry = meshBuilder.ToMesh();
            return CreateVisual3D(geometry, color);
        }

        private ModelVisual3D CreateVisual3D(MeshGeometry3D geometry, Color color)
        {
            var material = new DiffuseMaterial(new SolidColorBrush(color));
            var model = new GeometryModel3D(geometry, material);
            model.BackMaterial = material; // Show both sides

            var visual = new ModelVisual3D();
            visual.Content = model;

            return visual;
        }

        private Color GetSelectedColor()
        {
            return cmbColor.SelectedIndex switch
            {
                0 => Colors.Red,
                1 => Colors.Blue,
                2 => Colors.Green,
                3 => Colors.Yellow,
                4 => Colors.Purple,
                _ => Colors.Gray
            };
        }

        private void UpdateShapesList()
        {
            lstShapes.Items.Clear();
            foreach (var shape in shapes)
            {
                lstShapes.Items.Add($"{shape.Type} {shape.Id} - ({shape.Position.X}, {shape.Position.Y}, {shape.Position.Z})");
            }
        }

        private void LstShapes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (lstShapes.SelectedIndex >= 0 && lstShapes.SelectedIndex < shapes.Count)
            {
                var selectedShape = shapes[lstShapes.SelectedIndex];

                // Update input fields with selected shape's properties
                txtX.Text = selectedShape.Position.X.ToString();
                txtY.Text = selectedShape.Position.Y.ToString();
                txtZ.Text = selectedShape.Position.Z.ToString();

                // You could add more functionality here, like editing or deleting selected shapes
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            // Remove all shapes from viewport
            for (int i = viewport3D.Children.Count - 1; i >= 0; i--)
            {
                if (viewport3D.Children[i] is ModelVisual3D visual && visual is not (DefaultLights or GridLinesVisual3D))
                    viewport3D.Children.RemoveAt(i);
            }

            shapes.Clear();
            shapeCounter = 1;
            UpdateShapesList();
        }
    }

    public class ShapeInfo
    {
        public int Id { get; set; }
        public ModelVisual3D Visual { get; set; }
        public string Type { get; set; }
        public Point3D Position { get; set; }
        public Color Color { get; set; }
    }
}