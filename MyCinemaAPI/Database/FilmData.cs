using MyCinemaAPI.Models;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyCinemaAPI.Database
{
    public static class FilmData
    {
        private static readonly string ConnectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=1111;Database=webfilm";

        // Получить все фильмы
        public static async Task<List<Film>> GetAllFilmsAsync()
        {
            var films = new List<Film>();
            const string sql = "SELECT * FROM \"Films\";";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                await connection.OpenAsync();
                await using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        films.Add(new Film
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Title = reader.GetString(reader.GetOrdinal("title")),
                            Description = reader.GetString(reader.GetOrdinal("descriprion")),
                            PhotoPath = reader.GetString(reader.GetOrdinal("photopath")),
                            Year = reader.GetInt32(reader.GetOrdinal("year"))
                        });
                    }
                }
            }
            return films;
        }

        // Получить фильм по ID
        public static async Task<Film> GetFilmByIdAsync(int id)
        {
            Film film = null;
            const string sql = "SELECT * FROM \"Films\" WHERE \"id\" = @id;";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                await connection.OpenAsync();
                await using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        film = new Film
                        {
                            Id = reader.GetInt32(reader.GetOrdinal("id")),
                            Title = reader.GetString(reader.GetOrdinal("title")),
                            Description = reader.GetString(reader.GetOrdinal("descriprion")),
                            PhotoPath = reader.GetString(reader.GetOrdinal("photopath")),
                            Year = reader.GetInt32(reader.GetOrdinal("year"))
                        };
                    }
                }
            }
            return film;
        }

        // Добавить новый фильм
        public static async Task<int> AddFilmAsync(Film film)
        {
            const string sql = @"
                INSERT INTO ""Films"" (title, descriprion, photopath, year)
                VALUES (@title, @desc, @photo, @year)
                RETURNING id;";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@title", film.Title);
                command.Parameters.AddWithValue("@desc", film.Description ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@photo", film.PhotoPath ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@year", film.Year);

                await connection.OpenAsync();
                var newId = await command.ExecuteScalarAsync();
                return Convert.ToInt32(newId);
            }
        }

        // Удалить фильм по ID
        public static async Task<bool> DeleteFilmAsync(int id)
        {
            const string sql = "DELETE FROM \"Films\" WHERE \"id\" = @id;";

            await using (var connection = new NpgsqlConnection(ConnectionString))
            await using (var command = new NpgsqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@id", id);
                await connection.OpenAsync();
                int rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
        }
    }
}