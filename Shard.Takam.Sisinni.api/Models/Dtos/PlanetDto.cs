﻿using System.Text.Json.Serialization;
using Shard.Shared.Core;

namespace Shard.Takam.Sisinni.Api.Models.Dtos;

public class PlanetDto
{
    public string Name { get; init; }  
    public int Size { get; init; }
    
    
    public PlanetDto(string name, int size)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentException("Planet name cannot be null or empty", nameof(name));
        
        if (size <= 0)
            throw new ArgumentException("Planet size must be a positive number", nameof(size));

        Name = name;
        Size = size;
    }
}
