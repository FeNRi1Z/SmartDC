import * as signalR from '@microsoft/signalr';

const connection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5181/hubs/sensor-events')
  .withAutomaticReconnect()
  .build();

export const startConnection = async () => {
  if (connection.state === 'Disconnected') {
    await connection.start();
    console.log('✅ SignalR connected');
  }
};

export const getConnection = () => connection;
