using training_service.Models;
using MongoDB.Driver;
using System.Data;
using System.Diagnostics;


namespace training_service.Services
{
    public class TrainingService
    {
        private readonly IMongoCollection<Training> _programs;

        private readonly IMongoCollection<Coach> _coaches;

        private const int LIMIT_OF_PROGRAMS = 1000;

        public TrainingService(
            IMongoClient mongoClient,
            IDataBaseSettings settings
            )
        {

            var mongoDatabase = mongoClient.GetDatabase(
                settings.DatabaseName);

            _programs = mongoDatabase.GetCollection<Training>(
                settings.CollectionNameTraining);

            _coaches = mongoDatabase.GetCollection<Coach>(
                settings.CollectionNameCoach);

        }
        public List<TrainingOutput> GetRandom(int count)
        {
            var pipeline = new EmptyPipelineDefinition<Training>()
                .Sample(count);
            var programs = _programs.Aggregate(pipeline).ToList();

            return programs
                .Select
                (
                    element => MapToOutput(element)
                )
                .ToList();
        }

        public List<TrainingOutput> GetOrder()
        {
            var programs = _programs.Find(_ => true).ToList();
            return programs.Select(
                element => MapToOutput(element)
                )
                .ToList();
        }

        public List<TrainingOutput> GetAll()
        {

            long count = _programs.CountDocuments(_ => true);
            if (count == LIMIT_OF_PROGRAMS)
            {
                return GetRandom(LIMIT_OF_PROGRAMS);
            }
            else
            {
                return GetOrder();
            }
        }

        public TrainingOutput? GetById(String id)
        {
            var element = _programs.Find(element => element.Id.Equals(id)).FirstOrDefault();
            if (element == null)
            {
                return null;
            }
            return MapToOutput(element);
        }

        public Training? Create(TrainingInput program)
        {
            var coach = _coaches.Find(element => element.Id.Equals(program.IdCoach)).FirstOrDefault();
            if (coach == null)
            {
                return null;
            }
            Stopwatch sw = Stopwatch.StartNew();
            _programs.InsertOne(MapToModel(program));
            return MapToModel(program);
        }

        public ReplaceOneResult? Update(String id, TrainingInput program)
        {
            var coach = _coaches.Find(element => element.Id.Equals(program.IdCoach)).FirstOrDefault();
            if (coach == null)
            {
                return null;
            }
            var currentProgram = MapToModel(program);
            currentProgram.Id = id;
            Stopwatch sw = Stopwatch.StartNew();
            var result = _programs.ReplaceOne(element => element.Id.Equals(id), currentProgram);
            return result;
        }

        public DeleteResult Delete(String id)
        {
            Stopwatch sw = Stopwatch.StartNew();
            var result = _programs.DeleteOne(element => element.Id.Equals(id));
            return result;
        }

        public DeleteResult DeleteAll()
        {
            Stopwatch sw = Stopwatch.StartNew();
            var filter = Builders<Training>.Filter.Empty;
            var result = _programs.DeleteMany(filter);
            sw.Stop();
            return result;
        }

        private static TrainingOutput MapToOutput(Training program)
        {
            return new TrainingOutput
            {
                Id = program.Id,
                Specializaion = program.Specializaion,
                Title = program.Title,
                Level = program.Level,
                IdCoach = program.IdCoach,
                Price = program.Price,
                Date = program.Date
            };
        }

        private static Training MapToModel(TrainingInput program)
        {
            return new Training
            {
                Specializaion = program.Specializaion,
                Title = program.Title,
                Level = program.Level,
                IdCoach = program.IdCoach,
                Price = program.Price,
                Date = program.Date
            };
        }
    }
}