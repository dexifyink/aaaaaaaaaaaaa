using System;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

namespace r.e.p.o_cheat.Cheats
{
    static class ObjectCleaner
    {
        public static void DeleteAllObjects(bool deleteEnemies = true, bool deleteItems = true, bool deletePlayers = false)
        {
            Hax2.Log1("Starting object deletion...");
            int totalDeleted = 0;
            
            // Delete enemies
            if (deleteEnemies)
            {
                int enemiesDeleted = DeleteEnemies();
                totalDeleted += enemiesDeleted;
            }
            
            // Delete valuable items
            if (deleteItems)
            {
                int itemsDeleted = DeleteItems();
                totalDeleted += itemsDeleted;
            }
            
            // Delete other players (risky)
            if (deletePlayers)
            {
                int playersDeleted = DeletePlayers();
                totalDeleted += playersDeleted;
            }
            
            Hax2.Log1($"Deletion complete. Removed {totalDeleted} objects from the game.");
        }
        
        private static int DeleteEnemies()
        {
            int count = 0;
            try
            {
                DebugCheats.UpdateEnemyList(); // Make sure list is current
                
                foreach (var enemy in DebugCheats.enemyList)
                {
                    if (enemy != null && enemy.gameObject != null)
                    {
                        if (PhotonNetwork.IsConnected)
                        {
                            PhotonView pv = enemy.gameObject.GetComponent<PhotonView>();
                            if (pv != null && (pv.IsMine || PhotonNetwork.IsMasterClient))
                            {
                                PhotonNetwork.Destroy(enemy.gameObject);
                            }
                        }
                        else
                        {
                            UnityEngine.Object.Destroy(enemy.gameObject);
                        }
                        count++;
                    }
                }
                DebugCheats.enemyList.Clear();
                Hax2.Log1($"Deleted {count} enemies");
            }
            catch (Exception e)
            {
                Hax2.Log1($"Error deleting enemies: {e.Message}");
            }
            return count;
        }
        
        private static int DeleteItems()
        {
            int count = 0;
            try
            {
                foreach (var item in DebugCheats.valuableObjects)
                {
                    if (item != null)
                    {
                        var transform = item.GetType().GetProperty("transform", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.GetValue(item) as Transform;
                        if (transform != null && transform.gameObject != null)
                        {
                            if (PhotonNetwork.IsConnected)
                            {
                                PhotonView pv = transform.gameObject.GetComponent<PhotonView>();
                                if (pv != null && (pv.IsMine || PhotonNetwork.IsMasterClient))
                                {
                                    PhotonNetwork.Destroy(transform.gameObject);
                                }
                                else
                                {
                                    transform.gameObject.SetActive(false); // Hide if can't destroy
                                }
                            }
                            else
                            {
                                UnityEngine.Object.Destroy(transform.gameObject);
                            }
                            count++;
                        }
                    }
                }
                DebugCheats.valuableObjects.Clear();
                Hax2.Log1($"Deleted {count} valuable items");
            }
            catch (Exception e)
            {
                Hax2.Log1($"Error deleting items: {e.Message}");
            }
            return count;
        }
        
        private static int DeletePlayers()
        {
            int count = 0;
            try
            {
                GameObject localPlayer = DebugCheats.GetLocalPlayer();
                var players = SemiFunc.PlayerGetList();
                
                if (players != null)
                {
                    foreach (var player in players)
                    {
                        if (player == null) continue;
                        
                        var transform = player.GetType().GetProperty("transform", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)?.GetValue(player) as Transform;
                        if (transform != null && transform.gameObject != null && transform.gameObject != localPlayer)
                        {
                            if (PhotonNetwork.IsConnected)
                            {
                                PhotonView pv = transform.gameObject.GetComponent<PhotonView>();
                                if (pv != null && (pv.IsMine || PhotonNetwork.IsMasterClient))
                                {
                                    PhotonNetwork.Destroy(transform.gameObject);
                                    count++;
                                }
                            }
                            else
                            {
                                UnityEngine.Object.Destroy(transform.gameObject);
                                count++;
                            }
                        }
                    }
                }
                Hax2.Log1($"Deleted {count} players (excluding local player)");
            }
            catch (Exception e)
            {
                Hax2.Log1($"Error deleting players: {e.Message}");
            }
            return count;
        }
    }
}
