import { defineStore } from 'pinia';
import api from '../api/axios';

import { ElMessage } from 'element-plus';

export const useSensorStore = defineStore('sensor', {
  state: () => ({
    events_mock: [
      // Original 50 items with 'floor' added and 'timestamp' modified
      {
        eventType: 'Critical High',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 01',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-CRAC-01',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-27 11:35:11',
      },
      {
        eventType: 'Normal',
        room: 'Lobby',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-Lobby-01',
        sensorType: 'Cam.',
        sensorName: 'Motion-Lobby-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-27 10:42:50',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 01',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-CRAC-01',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-27 09:30:22',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 02',
        sensorType: 'Power',
        sensorName: 'Voltage-CH-02',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-27 08:25:05',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 05',
        sensorType: 'Humid.',
        sensorName: 'Humid-In-CRAC-05',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-27 07:22:02',
      },
      {
        eventType: 'Critical High',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 04',
        sensorType: 'Power',
        sensorName: 'Current-CRAC-04',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-27 06:15:33',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 1',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-DH1-Rack07',
        sensorType: 'Cam.',
        sensorName: 'Image-Quality-CAM-DH1-07',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-27 05:13:19',
      },
      {
        eventType: 'Critical Low',
        room: 'Cooling Plant',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 01',
        sensorType: 'Temp.',
        sensorName: 'Temp-Coolant-CH-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-27 04:11:08',
      },
      {
        eventType: 'Normal',
        room: 'Corridor A',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-CorridorA-02',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-CorridorA-02',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-27 03:05:40',
      },
      {
        eventType: 'Critical High',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 03',
        sensorType: 'Humid.',
        sensorName: 'Humid-Out-CRAC-03',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-27 02:02:12',
      },
      {
        eventType: 'Normal',
        room: 'Loading Dock',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-Dock-04',
        sensorType: 'Cam.',
        sensorName: 'Tamper-CAM-Dock-04',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-26 23:58:00',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 02',
        sensorType: 'Power',
        sensorName: 'Power-CRAC-02',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-26 22:55:00',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 06',
        sensorType: 'Temp.',
        sensorName: 'Temp-In-CRAC-06',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-26 21:52:21',
      },
      {
        eventType: 'Lost',
        room: 'Data Hall 1',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-DH1-Aisle3',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-DH1-A3',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-26 20:45:10',
      },
      {
        eventType: 'Anomaly',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 02',
        sensorType: 'Power',
        sensorName: 'Consumption-CH-02',
        suggestion:
          'Power consumption pattern deviates from baseline. Check for inefficiency. inefficiency. inefficiency.  inefficiency.  inefficiency.  inefficiency.  inefficiency.  inefficiency.  inefficiency.  inefficiency.  inefficiency.  inefficiency. ',
        floor: 5,
        timestamp: '2025-10-26 19:42:33',
      },
      {
        eventType: 'Critical High',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 05',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-CRAC-05',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-26 18:35:00',
      },
      {
        eventType: 'Normal',
        room: 'Cooling Plant',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 02',
        sensorType: 'Power',
        sensorName: 'Voltage-CH-02',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-26 17:30:15',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 04',
        sensorType: 'Humid.',
        sensorName: 'Humid-In-CRAC-04',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-26 16:25:55',
      },
      {
        eventType: 'Normal',
        room: 'Perimeter West',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-Perimeter-W-07',
        sensorType: 'Cam.',
        sensorName: 'Offline-CAM-Perimeter-W-07',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-26 15:22:18',
      },
      {
        eventType: 'Normal',
        room: 'Electrical Room',
        equipmentType: 'Air Cond.',
        equipmentName: 'ElecRoom-AC-01',
        sensorType: 'Temp.',
        sensorName: 'Temp-ElecRoom-AC-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-26 14:15:00',
      },
      {
        eventType: 'Critical High',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 01',
        sensorType: 'Power',
        sensorName: 'Current-CRAC-01',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-26 13:10:17',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 03',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-CRAC-03',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-25 12:05:00',
      },
      {
        eventType: 'Critical Low',
        room: 'Server Room B',
        equipmentType: 'Air Cond.',
        equipmentName: 'SR-B-AC-01',
        sensorType: 'Temp.',
        sensorName: 'Temp-In-SR-B-AC-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-25 11:55:11',
      },
      {
        eventType: 'Anomaly',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 06',
        sensorType: 'Humid.',
        sensorName: 'Humid-In-CRAC-06',
        suggestion:
          'Humidity readings are fluctuating wildly. Sensor may need calibration.',
        floor: 2,
        timestamp: '2025-10-25 10:52:49',
      },
      {
        eventType: 'Normal',
        room: 'Network Closet',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-NetCloset-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-NetCloset-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-25 09:45:30',
      },
      {
        eventType: 'Critical High',
        room: 'Server Room A',
        equipmentType: 'Air Cond.',
        equipmentName: 'SR-A-AC-01',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-SR-A-AC-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-25 08:42:01',
      },
      {
        eventType: 'Lost',
        room: 'Electrical Room',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-ElecRoom-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-ElecRoom-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-25 07:30:00',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 02',
        sensorType: 'Humid.',
        sensorName: 'Humid-Out-CRAC-02',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-25 06:25:23',
      },
      {
        eventType: 'Normal',
        room: 'Security Office',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-Main-Entrance',
        sensorType: 'Cam.',
        sensorName: 'Motion-Main-Entrance',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-25 05:21:59',
      },
      {
        eventType: 'Normal',
        room: 'Server Room B',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-SR-B-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-SR-B-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-25 04:15:00',
      },
      {
        eventType: 'Critical High',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 05',
        sensorType: 'Power',
        sensorName: 'Current-CRAC-05',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-24 23:10:44',
      },
      {
        eventType: 'Normal',
        room: 'Server Room C',
        equipmentType: 'Air Cond.',
        equipmentName: 'SR-C-AC-01',
        sensorType: 'Temp.',
        sensorName: 'Temp-In-SR-C-AC-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-24 22:05:19',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 1',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-DH1-Rack09',
        sensorType: 'Cam.',
        sensorName: 'Tamper-CAM-DH1-R09',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-24 21:01:03',
      },
      {
        eventType: 'Critical Low',
        room: 'Electrical Room',
        equipmentType: 'Air Cond.',
        equipmentName: 'ElecRoom-AC-01',
        sensorType: 'Power',
        sensorName: 'Voltage-ElecRoom-AC-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-24 20:55:08',
      },
      {
        eventType: 'Lost',
        room: 'Data Hall 2',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-DH2-Aisle1',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-DH2-A1',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-24 19:45:15',
      },
      {
        eventType: 'Critical High',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 01',
        sensorType: 'Humid.',
        sensorName: 'Humid-CH-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-24 18:40:59',
      },
      {
        eventType: 'Anomaly',
        room: 'Network Closet',
        equipmentType: 'Air Cond.',
        equipmentName: 'NetCloset-AC-01',
        sensorType: 'Temp.',
        sensorName: 'Temp-NetCloset-AC-01',
        suggestion:
          'Temperature rising despite AC being active. Check for blockages.',
        floor: 4,
        timestamp: '2025-10-24 17:38:21',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 3',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-DH3-Rack31',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-DH3-R31',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-24 16:30:10',
      },
      {
        eventType: 'Critical Low',
        room: 'Cooling Plant',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 01',
        sensorType: 'Power',
        sensorName: 'Current-CH-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-24 15:22:45',
      },
      {
        eventType: 'Normal',
        room: 'Server Room A',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-SR-A-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-SR-A-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-23 14:15:00',
      },
      {
        eventType: 'Critical High',
        room: 'Server Room C',
        equipmentType: 'Air Cond.',
        equipmentName: 'SR-C-AC-01',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-SR-C-AC-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-23 13:12:11',
      },
      {
        eventType: 'Normal',
        room: 'Lobby',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-Lobby-02',
        sensorType: 'Cam.',
        sensorName: 'Offline-CAM-Lobby-02',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-23 12:08:54',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 02',
        sensorType: 'Humid.',
        sensorName: 'Humid-In-CRAC-02',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-23 11:00:00',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 04',
        sensorType: 'Power',
        sensorName: 'Voltage-CRAC-04',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-22 23:55:13',
      },
      {
        eventType: 'Normal',
        room: 'Network Closet',
        equipmentType: 'Air Cond.',
        equipmentName: 'NetCloset-AC-01',
        sensorType: 'Power',
        sensorName: 'Power-NetCloset-AC-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-22 22:45:00',
      },
      {
        eventType: 'Critical High',
        room: 'Server Room B',
        equipmentType: 'Air Cond.',
        equipmentName: 'SR-B-AC-01',
        sensorType: 'Humid.',
        sensorName: 'Humid-Out-SR-B-AC-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-22 21:43:02',
      },
      {
        eventType: 'Anomaly',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 01',
        sensorType: 'Temp.',
        sensorName: 'Temp-Return-CH-01',
        suggestion:
          'Return water temperature is too high. Check for circulation issues.',
        floor: 1,
        timestamp: '2025-10-22 20:39:18',
      },
      {
        eventType: 'Lost',
        room: 'Security Office',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-SEC-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-SEC-01',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-22 19:30:00',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 01',
        sensorType: 'Power',
        sensorName: 'Voltage-CRAC-01',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-21 18:24:11',
      },
      {
        eventType: 'Normal',
        room: 'Server Room C',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-SR-C-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-SR-C-01',
        suggestion: '',
        floor: 4,
        timestamp: '2025-10-21 17:15:00',
      },
      // New 10 items
      {
        eventType: 'Critical High',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 02',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-CRAC-02',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-21 16:50:30',
      },
      {
        eventType: 'Normal',
        room: 'Corridor B',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-CorridorB-01',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-CorridorB-01',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-21 15:45:00',
      },
      {
        eventType: 'Anomaly',
        room: 'Electrical Room',
        equipmentType: 'Air Cond.',
        equipmentName: 'ElecRoom-AC-01',
        sensorType: 'Power',
        sensorName: 'Current-ElecRoom-AC-01',
        suggestion:
          'Current draw is abnormally low. Check for compressor failure.',
        floor: 1,
        timestamp: '2025-10-21 14:33:11',
      },
      {
        eventType: 'Critical Low',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 05',
        sensorType: 'Humid.',
        sensorName: 'Humid-In-CRAC-05',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-21 13:20:05',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 2',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-DH2-Rack20',
        sensorType: 'Cam.',
        sensorName: 'Status-CAM-DH2-R20',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-20 22:10:00',
      },
      {
        eventType: 'Critical High',
        room: 'Cooling Plant',
        equipmentType: 'Air Cond.',
        equipmentName: 'Chiller Unit 02',
        sensorType: 'Temp.',
        sensorName: 'Temp-Out-CH-02',
        suggestion: '',
        floor: 1,
        timestamp: '2025-10-20 21:05:48',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 1',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 01',
        sensorType: 'Humid.',
        sensorName: 'Humid-In-CRAC-01',
        suggestion: '',
        floor: 3,
        timestamp: '2025-10-20 20:00:00',
      },
      {
        eventType: 'Lost',
        room: 'Data Hall 3',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 06',
        sensorType: 'Power',
        sensorName: 'Connection-CRAC-06',
        suggestion: '',
        floor: 2,
        timestamp: '2025-10-20 19:00:12',
      },
      {
        eventType: 'Normal',
        room: 'Rooftop',
        equipmentType: 'CCTV',
        equipmentName: 'CAM-Rooftop-E-01',
        sensorType: 'Cam.',
        sensorName: 'Image-Quality-CAM-Rooftop-E-01',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-20 18:30:59',
      },
      {
        eventType: 'Normal',
        room: 'Data Hall 2',
        equipmentType: 'Air Cond.',
        equipmentName: 'CRAC Unit 04',
        sensorType: 'Temp.',
        sensorName: 'Temp-In-CRAC-04',
        suggestion: '',
        floor: 5,
        timestamp: '2025-10-20 17:45:00',
      },
    ],
    loadingEvents: false,
    errorEvents: null,
    eventFilter: {
      active: false,
      searchKeyword: '',
      eventType: [],
      equipmentType: [],
      sensorType: [],
      room: [],
      floor: [],
      dateTimeRange: null,
    },

    equipments: [],
    loadingEquipments: false,
    errorEquipments: null,
    equipmentFilter: {
      active: false,
      searchKeyword: '',
      equipmentType: [],
      room: [],
      floor: [],
      status: [],
    },

    equipmentById: {},
    loadingEquipment: false,
    errorEquipment: null,

    rooms: [],
    equipmentTypes: [],
    sensorTypes: [],
  }),
  getters: {
    filteredEventData(state) {
      const list = Array.isArray(state.events_mock)
        ? [...state.events_mock]
        : [];
      const f = state.eventFilter;

      if (list.length === 0) return [];

      // Search text
      if (f.searchKeyword?.trim()) {
        const kw = f.searchKeyword.toLowerCase();
        list.splice(
          0,
          list.length,
          ...list.filter((row) =>
            Object.values(row).some((v) =>
              String(v).toLowerCase().includes(kw),
            ),
          ),
        );
      }

      if (f.eventType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.eventType.includes(r.eventType)),
        );
      }

      if (f.equipmentType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.equipmentType.includes(r.equipmentType)),
        );
      }

      if (f.sensorType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.sensorType.includes(r.sensorType)),
        );
      }

      if (f.room?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.room.includes(r.room)),
        );
      }

      if (f.floor?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.floor.includes(r.floor)),
        );
      }

      if (f.dateTimeRange?.length === 2) {
        const [start, end] = f.dateTimeRange.map((d) => new Date(d).getTime());
        list.splice(
          0,
          list.length,
          ...list.filter((r) => {
            const t = new Date(r.timestamp).getTime();
            return t >= start && t <= end;
          }),
        );
      }

      return list;
    },
    filteredEquipmentData(state) {
      const list = Array.isArray(state.equipments) ? [...state.equipments] : [];
      const f = state.equipmentFilter;

      if (list.length === 0) return [];

      if (f.searchKeyword?.trim()) {
        const kw = f.searchKeyword.toLowerCase();
        list.splice(
          0,
          list.length,
          ...list.filter((row) =>
            Object.values(row).some((v) =>
              String(v).toLowerCase().includes(kw),
            ),
          ),
        );
      }

      if (f.equipmentType?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.equipmentType.includes(r.equipment_type)),
        );
      }

      if (f.room?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.room.includes(r.room)),
        );
      }

      if (f.floor?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.floor.includes(r.floor)),
        );
      }

      if (f.status?.length > 0) {
        list.splice(
          0,
          list.length,
          ...list.filter((r) => f.status.includes(r.status)),
        );
      }

      return list;
    },
    roomOptions(state) {
      if (!Array.isArray(state.rooms) || state.rooms.length === 0) return [];
      return state.rooms.map((item) => ({
        id: item.id,
        room_name: item.name,
        floor: item.more_data,
      }));
    },
    floorOptions(state) {
      if (!Array.isArray(state.rooms) || state.rooms.length === 0) return [];
      const floors = state.rooms.map((r) => r.more_data).filter((f) => !!f);
      return [...new Set(floors)];
    },
    equipmentTypeOptions(state) {
      if (
        !Array.isArray(state.equipmentTypes) ||
        state.equipmentTypes.length === 0
      )
        return [];
      return state.equipmentTypes.map((item) => ({
        id: item.id,
        type_name: item.name,
      }));
    },
    sensorTypeOptions(state) {
      if (!Array.isArray(state.sensorTypes) || state.sensorTypes.length === 0)
        return [];
      return state.sensorTypes.map((item) => ({
        id: item.id,
        type_name: item.name,
        data_unit: item.more_data,
      }));
    },
  },
  actions: {
    async fetchRooms(force = false) {
      if (this.rooms.length > 0 && !force) return;
      try {
        const res = await api.get('/api/rooms');
        this.rooms = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch rooms:', err);
      }
    },
    async fetchEquipmentTypes(force = false) {
      if (this.equipmentTypes.length > 0 && !force) return;
      try {
        const res = await api.get('/api/equipment-types');
        this.equipmentTypes = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch equipment types:', err);
      }
    },
    async fetchEquipments() {
      this.loadingEquipments = true;
      this.errorEquipments = null;
      try {
        const res = await api.get('/api/equipments');
        this.equipments = res.data?.data ?? res.data ?? [];
      } catch (error) {
        console.error('Failed to fetch equipments:', error);
        this.equipments = []; // fallback safety
        this.errorEquipments =
          error.response?.data?.message || error.message || 'Unknown error';
      } finally {
        this.loadingEquipments = false;
      }
    },
    async fetchEquipmentById(equipmentId) {
      this.loadingEquipment = true;
      this.errorEquipment = null;
      try {
        const res = await api.get(`/api/equipments/${equipmentId}`);
        this.equipmentById = res.data?.data ?? res.data ?? {};
      } catch (error) {
        console.error('Failed to fetch equipment by ID:', error);
        this.equipmentById = null; // fallback safety
        this.errorEquipment =
          error.response?.data?.message || error.message || 'Unknown error';
      }
    },
    async fetchSensorTypes(force = false) {
      if (this.sensorTypes.length > 0 && !force) return;
      try {
        const res = await api.get('/api/sensor-types');
        this.sensorTypes = res.data.data || [];
      } catch (err) {
        console.error('Failed to fetch sensor types:', err);
      }
    },
    async addNewEquipment(equipmentData) {
      try {
        await api.post('/api/equipments', equipmentData);
        ElMessage({
          message: 'Add new equipment successfully.',
          type: 'success',
          duration: 2000,
        });
      } catch (error) {
        console.error('Failed to add new equipment:', error);
        ElMessage({
          message: 'Failed to add new equipment.',
          type: 'error',
          duration: 3000,
        });
      } finally {
        await this.fetchEquipments();
      }
    },
    async updateEquipment(equipmentId, equipmentData) {
      try {
        await api.patch(`/api/equipments/${equipmentId}`, equipmentData);
        ElMessage({
          message: 'Update equipment successfully.',
          type: 'success',
          duration: 2000,
        });
      } catch (error) {
        console.error('Failed to update equipment:', error);
        ElMessage({
          message: 'Failed to update equipment.',
          type: 'error',
          duration: 3000,
        });
      } finally {
        await this.fetchEquipmentById(equipmentId);
      }
    },
    async deleteEquipment(equipmentId) {
      try {
        await api.delete(`/api/equipments/${equipmentId}`);
        ElMessage({
          message: 'Delete equipment successfully.',
          type: 'success',
          duration: 2000,
        });
        return true;
      } catch (error) {
        console.error('Failed to delete equipment:', error);
        ElMessage({
          message: 'Failed to delete equipment.',
          type: 'error',
          duration: 3000,
        });
        return false;
      }
    },
    async updateSensor(equipmentId, sensorId, sensorData) {
      try {
        await api.patch(`/api/sensors/${sensorId}`, sensorData);
        ElMessage({
          message: 'Update sensor successfully.',
          type: 'success',
          duration: 2000,
        });
      } catch (error) {
        console.error('Failed to update sensor:', error);
        ElMessage({
          message: 'Failed to update sensor.',
          type: 'error',
          duration: 3000,
        });
      } finally {
        await this.fetchEquipmentById(equipmentId);
      }
    },
    async deleteSensor(equipmentId, sensorId) {
      try {
        await api.delete(`/api/sensors/${sensorId}`);
        ElMessage({
          message: 'Delete sensor successfully.',
          type: 'success',
          duration: 2000,
        });
        return true;
      } catch (error) {
        console.error('Failed to delete sensor:', error);
        ElMessage({
          message: 'Failed to delete sensor.',
          type: 'error',
          duration: 3000,
        });
        return false;
      } finally {
        this.fetchEquipmentById(equipmentId);
      }
    },
    async preloadSensorManageData() {
      await Promise.all([
        this.fetchEquipments(),
        this.fetchRooms(),
        this.fetchEquipmentTypes(),
        this.fetchSensorTypes(),
      ]);
    },
    async preloadSensorMonitorData(equipment_id) {
      await Promise.all([
        this.fetchEquipmentById(equipment_id),
        this.fetchRooms(),
      ]);
    },
    applyFilters(payload, type) {
      if (type === 'event') {
        console.log('Apply Filter Payload:', payload);
        this.eventFilter = {
          active: false,
          searchKeyword: payload.searchKeywordTemp?.trim() || '',
          eventType: payload.eventTypeTemp || [],
          equipmentType: payload.equipmentTypeTemp || [],
          sensorType: payload.sensorTypeTemp || [],
          room: payload.roomTemp || [],
          floor: payload.floorTemp || [],
          dateTimeRange: payload.dateTimeRangeTemp || null,
        };
        console.log('Apply Filter:', this.eventFilter);
        this.eventFilter.active =
          !!this.eventFilter.searchKeyword ||
          this.eventFilter.eventType.length > 0 ||
          this.eventFilter.equipmentType.length > 0 ||
          this.eventFilter.sensorType.length > 0 ||
          this.eventFilter.room.length > 0 ||
          this.eventFilter.floor.length > 0 ||
          !!this.eventFilter.dateTimeRange;
      }

      if (type === 'equipment') {
        console.log('Apply Filter Payload:', payload);
        this.equipmentFilter = {
          active: false,
          searchKeyword: payload.searchKeywordTemp?.trim() || '',
          equipmentType: payload.equipmentTypeTemp || [],
          room: payload.roomTemp || [],
          floor: payload.floorTemp || [],
          status: payload.statusTemp || [],
        };
        console.log('Apply Filter:', this.equipmentFilter);
        this.equipmentFilter.active =
          !!this.equipmentFilter.searchKeyword ||
          this.equipmentFilter.equipmentType.length > 0 ||
          this.equipmentFilter.room.length > 0 ||
          this.equipmentFilter.floor.length > 0 ||
          this.equipmentFilter.status.length > 0;
      }
    },
    resetFilters(type) {
      if (type === 'event') {
        this.eventFilter = {
          active: false,
          searchKeyword: '',
          eventType: [],
          equipmentType: [],
          sensorType: [],
          room: [],
          floor: [],
          dateTimeRange: null,
        };
      } else if (type === 'equipment') {
        this.equipmentFilter = {
          active: false,
          searchKeyword: '',
          equipmentType: [],
          sensorType: [],
          room: [],
          floor: [],
          status: [],
        };
      }
    },
  },
});
