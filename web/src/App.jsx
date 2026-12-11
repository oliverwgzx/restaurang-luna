import { BookingProvider } from './context/BookingContext'
import Navigation from './components/Navigation'
import Hero from './components/Hero'
import Menu from './components/Menu'
import Booking from './components/booking/Booking'
import Footer from './components/Footer'

export default function App() {
  return (
    <>
      <Navigation />
      <main>
        <Hero />
        <Menu />
        <BookingProvider>
          <Booking />
        </BookingProvider>
      </main>
      <Footer />
    </>
  )
}
