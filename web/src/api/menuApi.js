import axios from "axios";
import { API_URL } from "./config";

export async function getMenu() {
  const { data } = await axios.get(`${API_URL}/menu`);
  return data;
}
