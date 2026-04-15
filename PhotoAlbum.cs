using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace PhotoManager
{
    public class PhotoAlbum
    {
        private List<Photo> photos = new List<Photo>();
        private ListView listView;

        public PhotoAlbum(ListView listView)
        {
            this.listView = listView;
            LoadPhotos();
        }

        private void LoadPhotos()
        {
            listView.Items.Clear();
            foreach (var photo in photos)
            {
                listView.Items.Add(new ListViewItem(new[]
                {
         photo.Path,
         photo.Description,
         photo.DateTaken.ToString("dd.MM.yyyy")
       }));
            }
        }

        public void AddPhoto()
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.InitialDirectory =
                  Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                openFileDialog.Title = "Выберите фото";
                openFileDialog.Filter =
                  "Изображения (*.jpg;*.png;*.jpeg)|*.jpg;*.png;*.jpeg";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var form = new AddPhotoForm())
                    {
                        if (form.ShowDialog() == DialogResult.OK)
                        {
                            photos.Add(new Photo(openFileDialog.FileName,
                              form.Description, form.DateTaken));
                            LoadPhotos();
                            MessageBox.Show("Фото добавлено.");
                        }
                    }
                }
            }
        }

        public void RemovePhoto()
        {
            if (listView.SelectedItems.Count == 0)
            {
                MessageBox.Show("Сначала выберите фото для удаления.");
                return;
            }
            var photoPath = listView.SelectedItems[0].SubItems[0].Text;
            photos.RemoveAll(p => p.Path == photoPath);
            LoadPhotos();
            MessageBox.Show("Фото удалено.");
        }

        public void SortPhotosByDate()
        {
            photos = photos.OrderBy(p => p.DateTaken).ToList();
            LoadPhotos();
            MessageBox.Show("Фото отсортированы по дате.");
        }
    }
}