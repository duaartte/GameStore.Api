using System.ComponentModel;
using GameStore.Api.Models;
using Microsoft.AspNetCore.SignalR;

namespace GameStore.Api.Dtos;

public record class GameDto
{

    public int Id { get; set; }
    public string Name { get; set;}
    public int GenreId { get ; set;} 
    public decimal Price { get ; set;} 
    public DateOnly ReleaseDate { get ; set;}
    public GameDto(int Id, string Name, int GenreId, decimal Price, DateOnly ReleaseDate)
    {
        this.Id = Id;
        this.Name = Name;
        this.GenreId = GenreId;
        this.Price = Price;
        this.ReleaseDate = ReleaseDate;
    }


};
