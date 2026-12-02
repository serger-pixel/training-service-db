using MongoDB.Driver;
using training_service.Models;


namespace training_service.Services
{
    public class CoachService
    {
        private readonly IMongoCollection<Coach> _coaches;

        private const int LIMIT_OF_COACHES = 1000;

        public CoachService(
            IMongoClient mongoClient,
            IDataBaseSettings settings
            )
        {
            var mongoDatabase = mongoClient.GetDatabase(
                settings.DatabaseName);

            _coaches = mongoDatabase.GetCollection<Coach>(
                settings.CollectionNameCoach);
        }

        public List<CoachOutput> GetRandom(int count)
        {
            var pipeline = new EmptyPipelineDefinition<Coach>()
                .Sample(count);
            var coachList = _coaches.Aggregate(pipeline).ToList();

            return coachList
                .Select
                (
                    element => MapToOutput(element)
                )
                .ToList();
        }

        public List<CoachOutput> GetOrder()
        {
            var coachList = _coaches.Find(_ => true).ToList();
            return coachList
                .Select
                (
                    element => MapToOutput(element)
                )
                .ToList();
        }

        public List<CoachOutput> GetAll()
        {

            long count = _coaches.CountDocuments(_ => true);
            if (count == LIMIT_OF_COACHES)
            {
                return GetRandom(LIMIT_OF_COACHES);
            }
            else
            {
                return GetOrder();
            }
        }

        public CoachOutput? GetById(String id)
        {

            var element = _coaches.Find(element => element.Id.Equals(id)).FirstOrDefault();
            if (element == null)
            {
                return null;
            }
            return MapToOutput(element);
        }

        public void Create(CoachInput coach)
        {
            _coaches.InsertOne(MapToModel(coach));
        }

        public ReplaceOneResult Update(String id, CoachInput coach)
        {
            var currentCoach = MapToModel(coach);
            currentCoach.Id = id;
            var result = _coaches.ReplaceOne(element => element.Id.Equals(id), currentCoach);
            return result;
        }

        public DeleteResult Delete(String id)
        {

            var result = _coaches.DeleteOne(element => element.Id.Equals(id));
            return result;
        }

        public DeleteResult DeleteAll()
        {

            var filter = Builders<Coach>.Filter.Empty;
            var result = _coaches.DeleteMany(filter);

            return result;
        }

        private static CoachOutput MapToOutput(Coach coach)
        {
            return new CoachOutput
            {
                Id = coach.Id,
                Name = coach.Name,
                MiddleName = coach.MiddleName,
                SecondName = coach.SecondName,
                MainEducation = coach.MainEducation,
                SubEducation = coach.SubEducation,
                Specializations = new List<TrainingType>(coach.Specializations)
            };
        }

        private static Coach MapToModel(CoachInput coach)
        {
            return new Coach
            {
                Name = coach.Name,
                MiddleName = coach.MiddleName,
                SecondName = coach.SecondName,
                MainEducation = coach.MainEducation,
                SubEducation = coach.SubEducation,
                Specializations = new List<TrainingType>(coach.Specializations)
            };
        }
    }
}