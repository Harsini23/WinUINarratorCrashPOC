using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace WinUITestCrash
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public ObservableCollection<Channel> Channels { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            InitializeChannels();
            ChannelsListView.ItemsSource = Channels;
        }

        private void InitializeChannels()
        {
            Channels = new ObservableCollection<Channel>
            {
                new Channel { Title = "Tech News Central", Description = "Stay updated with the latest technology news and reviews from around the world.", LastMsg = "Check out the new AI breakthrough announced today! ??" },
                new Channel { Title = "Cooking Adventures", Description = "Discover amazing recipes and cooking techniques from professional chefs.", LastMsg = "Tonight's dinner: Homemade pasta with truffle sauce ??" },
                new Channel { Title = "Gaming Galaxy", Description = "Reviews, gameplay videos, and tips for the hottest video games.", LastMsg = "Just finished the new RPG - amazing storyline! ?????" },
                new Channel { Title = "Travel Wanderlust", Description = "Explore beautiful destinations and get travel tips for your next adventure.", LastMsg = "Planning a trip to Japan this spring ?? Any recommendations?" },
                new Channel { Title = "Fitness Focus", Description = "Workout routines, nutrition advice, and wellness tips for a healthy lifestyle.", LastMsg = "Completed my morning run - 5K in 25 minutes! ?????" },
                new Channel { Title = "Music Mania", Description = "Latest music releases, artist interviews, and behind-the-scenes content.", LastMsg = "The new album drop is absolutely incredible ??" },
                new Channel { Title = "Science Simplified", Description = "Complex scientific concepts explained in an easy-to-understand way.", LastMsg = "Did you know black holes can actually evaporate? ??" },
                new Channel { Title = "Art & Design Hub", Description = "Creative inspiration, tutorials, and showcases of amazing artwork.", LastMsg = "Working on a new digital painting project ??" },
                new Channel { Title = "Business Insights", Description = "Market analysis, entrepreneurship tips, and business strategy discussions.", LastMsg = "Market volatility continues - time to reassess portfolios ??" },
                new Channel { Title = "Movie Magic", Description = "Film reviews, movie news, and exclusive interviews with actors and directors.", LastMsg = "Just watched the latest blockbuster - mind blown! ??" }
            };
        }
    }
}
