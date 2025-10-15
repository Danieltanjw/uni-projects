
import MySQLdb.cursors
from flask_mysqldb import MySQL
from flask import session
import logging


def addtoRes(mysql, cursor, startdate, enddate, resdate, pax, price, custid, hotelid):
    # Check if account exists in DB
    cursor = mysql.connection.cursor(cursor)
    cursor.execute('INSERT INTO reservation(start_date, end_date, reservation_date, pax, price, cust_id, hotel_id) '
                   'VALUES (%s, %s, %s, %s, %s, %s, %s)',
                   (startdate, enddate, resdate, pax, price, custid, hotelid))
    mysql.connection.commit()

def addtoBookings(mysql, cursor, roomtype, hotelid):
    cursor = mysql.connection.cursor(cursor)
    cursor.execute('INSERT INTO booking(room_id, reservation_id) VALUES ((SELECT room_id FROM room WHERE type=%s AND hotel_id=%s AND room_id NOT IN (SELECT room_id FROM booking AS b ORDER BY room_id DESC) LIMIT 1), (SELECT reservation_id FROM reservation ORDER BY reservation_id DESC LIMIT 1))',
                   (roomtype, hotelid))

    mysql.connection.commit()

