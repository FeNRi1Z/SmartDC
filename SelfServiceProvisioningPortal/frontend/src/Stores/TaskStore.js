import { defineStore } from "pinia";
import axios from "axios";
import { HubConnection, HubConnectionBuilder } from "@microsoft/signalr";
export const useTaskStore = defineStore("taskStore", {
  state: () => ({
    token: localStorage.getItem("token"),
    isLoggedIn: !!localStorage.getItem("token"),
    tableEvent: [],
    tableRackBandwidth: [],
    tableRackCurrentDraw: [],
    selectEventRow: null,
    connection: null,
  }),
  getters: {
    unreadEventCount() {
      return this.tableEvent.filter((event) => !event.is_read).length;
    },
    allEvents() {
      return [...this.tableEvent].sort((a, b) => a.is_read - b.is_read);
    },
  },
  actions: {
    setToken(newToken) {
      this.token = newToken;
      this.isLoggedIn = true;
      localStorage.setItem("token", newToken);
    },
    clearToken() {
      this.token = null;
      this.isLoggedIn = false;
      localStorage.removeItem("token");
    },
    async fetchData(sortBy, sortOrder) {
      console.log("Fetching data with sortBy:", sortBy, "and sortOrder:", sortOrder);
      axios
        .get("http://localhost:5181/api/Event/GetAllEventsOfUser", {
          params: {
            sortBy,
            sortOrder,
          },
        })
        .then((response) => {
          console.log("--- 1. RAW DATA (SNAPSHOT) ---", JSON.parse(JSON.stringify(response.data.data)));
          const rawEvents = response.data.data;
          const cleanEvents = rawEvents.map(event =>{
            let cleanStatus = event.status;
            if (event.status === "NotApproved") {
              cleanStatus = "Not Approved";
            }  if (event.status === "InProgress") {
              cleanStatus = "In Progress";
            }
            return {
              ...event,
              timestamp: new Date(event.timestamp),
              status: cleanStatus
            }
          })
          this.tableEvent = cleanEvents;
          console.log(this.tableEvent);
        })
        .catch((error) => {
          console.error("Error fetching data:", error);
        });
    },
    async markAsRead(eventId) {
      const event = this.tableEvent.find((e) => e.id === eventId);
      if (event && !event.is_read) {
        event.is_read = true;
      }
      this.selectEventRow = eventId;
      try {
        await axios.post(
          `http://localhost:5181/api/Event/MarkEventAsRead`,
          null,
          { params: { 
            eventId: eventId 
          } 
        }
        );
        console.log(`Event ${eventId} marked as read on server.`);
      } catch (error) {
        console.error(`Error marking event ${eventId} as read:`, error);
      }
    },
    async fetchRack(type){
      if(type === "Bandwidth"){
        try{
          const response = await axios.get("http://localhost:5181/api/Rack/GetRacksByType",
          { params: { type: "Bandwidth" } })
          this.tableRackBandwidth = response.data;
        }
        catch(error){
          console.error("Error fetching bandwidth racks:", error);
        }
      }
      else if(type === "Colocation"){
        try{
          const response = await axios.get("http://localhost:5181/api/Rack/GetRacksByType", {
            params: {type: "Colocation"}
          });
          this.tableRackCurrentDraw = response.data;
        }
        catch(error){
          console.error("Error fetching colocation racks:", error);
        }
      }
    },
    async startConnect(){
      const connection = new HubConnectionBuilder()
        .withUrl("http://localhost:5181/chathub")
        .build();
      connection.on("NewEvents", (eventdetail) =>{
        this.tableEvent.push(eventdetail);
      })
      connection.on("StatusUpdated" , ()=>{
        this.fetchData("timestamp", "descending");
      })
      connection.on("RackUpdated", ()=>{
        this.fetchRack("Bandwidth");
        this.fetchRack("Colocation");
      })
      connection.start()
        .then(() => {
          console.log("Connected to SignalR hub")
          this.connection = connection;
    })
        .catch((err) => console.error("Error connecting to SignalR hub:", err));
      
    },
    async disConnect(){
      if(this.connection){
        await this.connection.stop();
        console.log("Disconnected from SignalR hub");
        this.connection = null;
      }
    }
  },
});
