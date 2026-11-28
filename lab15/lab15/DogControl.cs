using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace lab15
{
    public partial class DogControl
    {
        public string DogName
        {
            get
            {
                return (string)GetValue(DogNameProperty);
            }
            set 
            { 
                SetValue(DogNameProperty, value);
            }
        }

        public string Breed 
        { 
            get 
            {
                return (string)GetValue(BreedProperty);
            } 
            set
            {
                SetValue(BreedProperty, value);
            }
        }
        public string Description 
        {
            get
            {
                return (string)GetValue(BreedProperty);
            }
            set
            {
                SetValue(BreedProperty, value);
            }
        }
        public ImageSource Image 
        {
            get
            {
                return (ImageSource)GetValue(ImageProperty);
            }
            set
            {
                SetValue(ImageProperty, value);
            }

        }

        public static readonly DependencyProperty DogNameProperty;
        public static readonly DependencyProperty BreedProperty;
        public static readonly DependencyProperty DescriptionProperty;
        public static readonly DependencyProperty ImageProperty;
        static DogControl()
        {
            DogNameProperty = DependencyProperty.Register(
                    "DogName",
                    typeof(string),
                    typeof(DogControl),
                    new FrameworkPropertyMetadata(
                        string.Empty,
                        FrameworkPropertyMetadataOptions.AffectsMeasure |
                        FrameworkPropertyMetadataOptions.AffectsRender
                ));

            BreedProperty = DependencyProperty.Register(
                    "Breed",
                    typeof(string),
                    typeof(DogControl),
                    new FrameworkPropertyMetadata(
                        string.Empty,
                        FrameworkPropertyMetadataOptions.AffectsMeasure |
                        FrameworkPropertyMetadataOptions.AffectsRender
                ));

            DescriptionProperty = DependencyProperty.Register(
                    "Description",
                    typeof(string),
                    typeof(DogControl),
                    new FrameworkPropertyMetadata(
                        string.Empty,
                        FrameworkPropertyMetadataOptions.AffectsMeasure |
                        FrameworkPropertyMetadataOptions.AffectsRender
                ));

            ImageProperty = DependencyProperty.Register(
                    "Image",
                    typeof(ImageSource),
                    typeof(DogControl),
                    new FrameworkPropertyMetadata(
                        null,
                        FrameworkPropertyMetadataOptions.AffectsMeasure |
                        FrameworkPropertyMetadataOptions.AffectsRender
                )); ;
        }
    }
}
