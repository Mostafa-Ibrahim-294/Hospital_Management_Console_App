using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Model;

namespace Hospital.Services
{
    public class RoomService
    {
        private readonly AppDbContext _context;
        public RoomService(AppDbContext context)
        {
            _context = context;
        }
        public void AddRoom(string roomNumber, RoomType roomType)
        {
            var room = new Room
            {
                Number = roomNumber,
                Type = roomType,
            };
            _context.Rooms.Add(room);
            _context.SaveChanges();
        }
        public void ViewAllRooms()
        {
            var rooms = _context.Rooms.ToList();
            if (rooms.Count == 0)
            {
                Console.WriteLine("No rooms found.");
                return;
            }
            foreach (var room in rooms)
            {
                Console.WriteLine($"Room Number: {room.Number}, Type: {room.Type}");
            }
        }
        public void DeleteRoom(int roomId)
        {
            var room = _context.Rooms.Find(roomId);
            if (room == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }
            _context.Rooms.Remove(room);
            _context.SaveChanges();
            Console.WriteLine("Room deleted successfully.");
        }
        public void UpdateRoom(int roomId, string newRoomNumber, RoomType newRoomType)
        {
            var room = _context.Rooms.Find(roomId);
            if (room == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }
            room.Number = newRoomNumber;
            room.Type = newRoomType;
            _context.SaveChanges();
            Console.WriteLine("Room updated successfully.");
        }
    }
}
