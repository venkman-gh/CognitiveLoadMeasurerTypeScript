using CognitiveLoadMeasurer.Presentation.ViewModels;

namespace CognitiveLoadMeasurer.Presentation.Views
{
    public partial class    EditShapeImagePage : BasePage
    {
        private readonly EditShapeImageViewModel editShapeImageViewModel;
        private Guid shapeImageId;

        public EditShapeImagePage(EditShapeImageViewModel editShapeImageViewModel): base(editShapeImageViewModel)
        {
            InitializeComponent();
            this.editShapeImageViewModel=editShapeImageViewModel;
            BindingContext = editShapeImageViewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is EditShapeImageViewModel viewModel)
            {
                viewModel.LoadDataAsync();
            }
        }


    }
}