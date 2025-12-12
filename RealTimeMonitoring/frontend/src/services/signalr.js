import * as signalR from '@microsoft/signalr';

const connection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5181/hubs/sensor-events')
  .withAutomaticReconnect()
  .build();

const otherConnection = new signalR.HubConnectionBuilder()
  .withUrl('http://localhost:5182/chathub')
  .withAutomaticReconnect()
  .build();

export const startConnection = async () => {
  try {
    const promises = [];

    if (connection.state === 'Disconnected') {
      promises.push(
        connection.start().then(() => console.log('✅ Sensor Hub connected')),
      );
    }

    if (otherConnection.state === 'Disconnected') {
      promises.push(
        otherConnection
          .start()
          .then(() => console.log('✅ Other Hub connected')),
      );
    }
    await Promise.all(promises);
  } catch (err) {
    console.error('❌ SignalR Connection Error: ', err);
  }
};

export const getSensorConnection = () => connection;
export const getSelfServiceConnection = () => otherConnection;
