using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PhotoManager
{
    public partial class PhotoAlbumForm : Form
    {
        private PhotoAlbum photoAlbum;

        public PhotoAlbumForm()
        {
            InitializeComponent();
            
            addPhotoButton.Click += (s, e) => photoAlbum.AddPhoto();
            removePhotoButton.Click += (s, e) => photoAlbum.RemovePhoto();
            sortByDateButton.Click += (s, e) => photoAlbum.SortPhotosByDate();
            
            photoAlbum = new PhotoAlbum(listView);
        }
    }
}
