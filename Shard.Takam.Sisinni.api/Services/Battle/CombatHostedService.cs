﻿using Shard.Takam.Sisinni.Api.Managers.Battle.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos;
using Shard.Shared.Core;
using Shard.Takam.Sisinni.Api.Managers.User.Interfaces;
using Shard.Takam.Sisinni.Api.Models.Dtos.BattleShip.Interface;

namespace Shard.Takam.Sisinni.Api.Services.Battle
{
    public class CombatHostedService : BackgroundService
    {
        private readonly IUserManager _userManager;
        private readonly IBattleShipManager _battleShipManager;
        private readonly IClock _clock;
        private IShardTimer? _battleCheckTimer; 
        

        public CombatHostedService(IUserManager userManager, IBattleShipManager battleShipManager, IClock clock)
        {
            _userManager = userManager;
            _clock = clock;
            _battleShipManager = battleShipManager;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _battleCheckTimer = _clock.CreateTimer(async _ =>
            {
                var users = await _userManager.GetAllUsersAsync();
                foreach (var user in users)
                {
                    var combatUnits = user.Units.OfType<ICombatUnit>();

                    foreach (var unit in combatUnits) {
                        if (_clock.Now.Second % unit.ShootInterval == 0) {
                            var target = SelectTarget(unit, users, user);
                            ApplyDamageAsync(unit as UnitDto, target, unit.FirePower);
                        }
                    }
                }
                DisposeDestroyedBattleShipAsync(users);
                await Task.CompletedTask;
            }, null, TimeSpan.Zero, TimeSpan.FromSeconds(2)); 
        }
        
        
        private UnitDto? SelectTarget(ICombatUnit attacker, List<UserDto> allUsers, UserDto currentUser)
        {
            var enemyUnits = allUsers
                .Where(u => u != currentUser)  
                .SelectMany(u => u.Units.OfType<ICombatUnit>())  
                .Cast<UnitDto>()  
                .ToList();  

            
            return attacker switch {
                Fighter fighter => enemyUnits.OrderBy(u => fighter.Priority.IndexOf(u.Type)).FirstOrDefault(),
                Cruiser cruiser => enemyUnits.OrderBy(u => cruiser.Priority.IndexOf(u.Type)).FirstOrDefault(),
                Bomber bomber => enemyUnits.OrderBy(u => bomber.Priority.IndexOf(u.Type)).FirstOrDefault(),
                _ => null
            };
        }

        public async Task ApplyDamageAsync(UnitDto unit, UnitDto target, int damage)
        {
            if (unit is Cruiser && target is Bomber) {
                await _battleShipManager.UpdateBattleShipStateAsync(target.Id, damage/10);
            }
            else {
                await _battleShipManager.UpdateBattleShipStateAsync(target.Id, damage);
            }
        }

        public async Task DisposeDestroyedBattleShipAsync(List<UserDto> allUsers)
        {
            foreach (var user in allUsers)
            {
                var combatUnits = user.Units.OfType<ICombatUnit>();
                
                foreach (UnitDto unit in combatUnits.ToList()) {
                    if (unit.Health <= 0) {
                        await _battleShipManager.DestroyBattleShipAsync(unit);
                    }
                }

            }
        }
    }
}

