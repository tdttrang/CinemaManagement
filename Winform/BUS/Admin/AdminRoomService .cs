using DAL.Admin;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS.Admin
{
    public class AdminRoomService
    {
        private readonly RoomDAL _dal = new RoomDAL();

        public DataTable GetAllRooms()
        {
            return _dal.GetAllRooms();
        }

        public DataTable GetAllCinemas()
        {
            return _dal.GetAllCinemas();
        }

        public bool AddRoom(Room room)
        {
            return _dal.AddRoom(room);
        }

        public bool UpdateRoom(Room room)
        {
            return _dal.UpdateRoom(room);
        }

        public bool DeleteRoom(int roomID)
        {
            return _dal.DeleteRoom(roomID);
        }
    }
}
 
