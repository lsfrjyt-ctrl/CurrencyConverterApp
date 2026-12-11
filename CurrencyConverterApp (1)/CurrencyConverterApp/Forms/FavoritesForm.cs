using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : BaseRtlForm
    {
        private class FavoriteRow
        {
            public string FromCurrency { get; set; }
            public string ToCurrency { get; set; }
        }

        private readonly IFavoritesManager _favoritesService;
        private readonly Action<string, string> _onUsePair;

        public FavoritesForm(IFavoritesManager favoritesService, Action<string, string> onUsePair)
        {
            InitializeComponent();
            _favoritesService = favoritesService;
            _onUsePair = onUsePair;
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            var rows = new List<FavoriteRow>();
            foreach (Tuple<string, string> pair in _favoritesService.GetAllPairs())
            {
                rows.Add(new FavoriteRow { FromCurrency = pair.Item1, ToCurrency = pair.Item2 });
            }
            dgvFavorites.DataSource = rows;
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null)
            {
                MessageBox.Show("يرجى تحديد زوج عملات أولاً.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (dgvFavorites.CurrentRow.DataBoundItem is FavoriteRow row)
            {
                _onUsePair?.Invoke(row.FromCurrency, row.ToCurrency);
            }
        }

        private void btnUsePair_Click(object sender, EventArgs e) => UseSelectedPair();

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UseSelectedPair();
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow?.DataBoundItem is FavoriteRow row)
            {
                _favoritesService.RemovePair(row.FromCurrency, row.ToCurrency);
                LoadFavorites();
            }
            else
            {
                MessageBox.Show("يرجى تحديد صف لحذفه.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
