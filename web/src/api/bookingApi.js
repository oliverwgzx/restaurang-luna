import axios from "axios";

const API_URL = "https://localhost:7013/api/booking";

export async function getDayAvailability({ date, guests }) {
  const [year, month, day] = date.split("-").map(Number);
  const { data } = await axios.get(
    `${API_URL}/availability/${year}/${month}/${day}`,
    {
      params: { guests }, 
      withCredentials: true,  
    }
  );
  return data; 
}
export const createBooking = async (bookingData) => {
  const response = await axios.post(API_URL, bookingData, {
     withCredentials: true,
     });
  return response.data;
};
