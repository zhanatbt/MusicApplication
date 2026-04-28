using System.Collections.Generic;
using MusicApp.Data.Models;
using MusicApp.Data.Repositories;

namespace MusicApp.Data.Services
{
    public class RecommendationService
    {
        private readonly RecommendationRepository _recRepo;

        public RecommendationService(RecommendationRepository recRepo)
        {
            _recRepo = recRepo;
        }

        public void Submit(int userId, string trackTitle, string artistName,
            string albumName, string comment)
        {
            _recRepo.Add(new Recommendation
            {
                UserId = userId,
                TrackTitle = trackTitle,
                ArtistName = artistName,
                AlbumName = albumName,
                Comment = comment,
                Status = "Новая"
            });
            _recRepo.SaveChanges();
        }

        public IEnumerable<Recommendation> GetAll() => _recRepo.GetAll();
        public IEnumerable<Recommendation> GetByUser(int userId) => _recRepo.GetByUser(userId);
        public IEnumerable<Recommendation> GetNew() => _recRepo.GetByStatus("Новая");

        public void Accept(Recommendation rec, string adminComment)
        {
            rec.Status = "Принята";
            rec.AdminComment = adminComment;
            _recRepo.Update(rec);
            _recRepo.SaveChanges();
        }

        public void Reject(Recommendation rec, string adminComment)
        {
            rec.Status = "Отклонена";
            rec.AdminComment = adminComment;
            _recRepo.Update(rec);
            _recRepo.SaveChanges();
        }
    }
}