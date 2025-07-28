using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class RoomBUS
    {
        private RoomDAL roomDAL = new RoomDAL();

        public Room GetRoomByID(int roomID)
        {
            // Gọi hàm từ DAL để lấy thông tin phòng
            return roomDAL.GetRoomByID(roomID);
        }
    }
}
