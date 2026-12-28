import axios from "axios";
import { API_URL } from "./config";

const BOOKING_URL = `${API_URL}/booking`;

export async function getDayAvailability({ date, guests }) {
  const [year, month, day] = date.split("-").map(Number);
  const { data } = await axios.get(
    `${BOOKING_URL}/availability/${year}/${month}/${day}`,
    {
      params: { guests }, 
      withCredentials: true,  
    }
  );
  return data; 
}
// All tables, booked or not, so the floor plan can show the whole room.
export async function getTables() {
  const { data } = await axios.get(`${API_URL}/table`);
  return data;
}

export const createBooking = async (bookingData) => {
  const response = await axios.post(BOOKING_URL, bookingData, {
     withCredentials: true,
     });
  return response.data;
};

export function toUserMessage(error) {
  if (!error.response) return 'Vi får ingen kontakt med bokningen just nu. Försök igen om en stund.';
  if (error.response.status === 409) return 'Bordet hann tyvärr bli bokat. Gå tillbaka och välj ett annat.';
  if (error.response.status === 400) return 'Något i bokningen stämmer inte. Kontrollera uppgifterna och försök igen.';
  return 'Något gick fel hos oss. Försök igen om en stund.';
}
