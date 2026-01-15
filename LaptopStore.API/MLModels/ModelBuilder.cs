using Microsoft.ML;
using System;
using System.IO;

namespace LaptopStore.API.MLModels
{
    public static class ModelBuilder
    {
        private static string ModelFile = Path.Combine(AppContext.BaseDirectory, "LaptopPriceModel.zip");
        private static string TrainDataFile = Path.Combine(AppContext.BaseDirectory, "laptop_prices.csv");

        public static void CreateModel()
        {
            var mlContext = new MLContext(seed: 0);


            if (!File.Exists(TrainDataFile))
            {
                throw new FileNotFoundException($"Fisierul {TrainDataFile} nu a fost gasit.");
            }

            IDataView trainingDataView = mlContext.Data.LoadFromTextFile<LaptopData>(
                path: TrainDataFile,
                hasHeader: true,
                separatorChar: ',',
                allowQuoting: true,
                allowSparse: false);

            var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(outputColumnName: "CompanyEncoded", inputColumnName: nameof(LaptopData.Company))
                .Append(mlContext.Transforms.Categorical.OneHotEncoding(outputColumnName: "TypeNameEncoded", inputColumnName: nameof(LaptopData.TypeName)))
                .Append(mlContext.Transforms.Concatenate("Features",
                    "CompanyEncoded",
                    "TypeNameEncoded",
                    nameof(LaptopData.Ram),
                    nameof(LaptopData.Inches),
                    nameof(LaptopData.Weight)))
                .Append(mlContext.Regression.Trainers.Sdca(labelColumnName: "Price", maximumNumberOfIterations: 100)); // Algoritmul


            var model = pipeline.Fit(trainingDataView);


            mlContext.Model.Save(model, trainingDataView.Schema, ModelFile);

            Console.WriteLine($"Model salvat la: {ModelFile}");
        }
    }
}