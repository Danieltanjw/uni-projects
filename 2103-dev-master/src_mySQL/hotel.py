import MySQLdb.cursors
from flask_mysqldb import MySQL
from flask import session
import logging
import pprint


def retrieveHotelsFilter(mysql, cursor, area, start_date, end_date, amenities):
    hotelData = {}
    cursor1 = mysql.connection.cursor(cursor)
    area_query = amenities_query = ""

    if not area == "All":
        area_query = f"AND H.hotel_area LIKE '{area}'"

    if amenities:
        amenities_query = f"""  NATURAL JOIN
                                (SELECT hotel_id, type
                                FROM 	hotel_amen
                                WHERE 	amen_id in (SELECT  amenity_id 
                                                    FROM    amenities 
                                                    WHERE   amenity_name in ({str(amenities)[1:-1]})) 
                                GROUP 	BY hotel_id, type
                                HAVING  COUNT(*) = (SELECT  COUNT(*) 
                                                    FROM    amenities 
                                                    WHERE   amenity_name in ({str(amenities)[1:-1]}))) AS B """

    cursor1.execute(f"""    SELECT  *
                            FROM    (
                            SELECT 	H.hotel_id, R.room_id, R.type
                            FROM 	room as R, 
                                    hotel as H 
                            WHERE 	R.hotel_id = H.hotel_id
                                    {area_query}
                                    AND room_id NOT IN (    SELECT	room_id 
                                                            FROM 	reservation as RS, 
                                                                    booking as B
                                                            WHERE	'{start_date}' BETWEEN start_date AND end_date
                                                            OR 	    '{end_date}' BETWEEN start_date AND end_date
                                                            AND 	RS.reservation_id = B.reservation_id)
                                    ) AS A 
                            {amenities_query}    """)

    results = cursor1.fetchall()
    if not results:
        return None

    hotel_ids = set()
    room_ids = set()

    for result in results:
        hotel_ids.add(result.get('hotel_id'))
        room_ids.add(result.get('room_id'))

    query = "SELECT * FROM hotel WHERE hotel_id IN (%s)" % (
        ','.join(map(str, hotel_ids)))
    cursor1.execute(query)
    hotels = cursor1.fetchall()

    for hotel in hotels:
        hotel_id = hotel["hotel_id"]
        roomsData = retrieveRoomstoDisplayID(mysql, cursor, hotel_id, room_ids)
        hotelData[hotel_id] = [hotel, roomsData]

    return hotelData


def retrieveRoomstoDisplayID(mysql, cursor, hotel_id, room_ids):
    cursor = mysql.connection.cursor(cursor)

    query = """ SELECT COUNT(r.room_id) AS roomCount, MIN(r.price) AS bestprice , r.type, r.hotel_id,
                    GROUP_CONCAT(DISTINCT a.amenity_name SEPARATOR ', ') as amenities  
                FROM        room r, 
                            hotel_amen ha, 
                            amenities a
                WHERE       a.amenity_id = ha.amen_id
                AND         r.hotel_id = ha.hotel_id
                AND         ha.type = r.type
                AND         r.hotel_id = %s
                AND         r.room_id in (%s)
                GROUP BY    type 
                ORDER BY    FIELD(r.type, 'single', 'double', 'tripple', 'quad')
    """ % (hotel_id, ','.join(map(str, room_ids)))

    # print(query)
    cursor.execute(query)
    hotelRoomsOverview = cursor.fetchall()
    return hotelRoomsOverview


def getListOfRatings(mysql, cursor):
    query = """ SELECT CONVERT(r1.ratings, CHAR) as ratings , r1.hotel_name as review_hotel_name , 
                    r1.hotel_addr, r1.hotel_contact, r1.hotel_email 
                FROM    (
                SELECT ROUND(AVG(r.rev_rating),1) as ratings, h.hotel_name, h.hotel_addr, 
                    h.hotel_contact, h.hotel_email 
                FROM        review r,hotel h 
                WHERE       r.hotel_id = h.hotel_id 
                GROUP BY    h.hotel_id
                ) r1
    """
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query)
    ratings = cursor.fetchall()
    cursor.close()
    return ratings


def getListOfAmenities(mysql, cursor):
    query = """SELECT amenity_name FROM amenities"""

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query)
    amenities = cursor.fetchall()
    cursor.close()
    return amenities


def getListOfBusyPeriod(mysql, cursor, hotel_id):
    query = """ SELECT busy_period.ho_id, busy_period.month, convert(sum(busy_period.pax),char) as crowd 
                FROM    (
                SELECT date_format(rh.start_date, \"%%M\") as month, sum(rh.pax) as pax , h.hotel_id as ho_id 
                FROM        res_history rh, 
                            hotel h, 
                            reservation r 
                WHERE       rh.hotel_id = h.hotel_id 
                AND         r.hotel_id = h.hotel_id 
                AND         h.hotel_id = %s 
                GROUP BY    month 
                ORDER BY    month
                ) busy_period 
                GROUP BY    busy_period.month 
                ORDER BY    busy_period.month
    """

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query % hotel_id)

    busy_period = cursor.fetchall()
    cursor.close()
    return busy_period


def getListOfReviews(mysql, cursor, hotel_id):
    query = """ SELECT ho.hotel_id, rev.rev_comment AS comments, CONVERT(rev.rev_rating, CHAR) AS ratings, 
                    DATE_FORMAT(rev.date_reviewed, \"%%d %%M %%Y\") AS reviewed_date 
                FROM        hotel ho ,
                            review rev 
                WHERE       ho.hotel_id = rev.hotel_id 
                AND         ho.hotel_id = %s 
                ORDER BY    rev.date_reviewed DESC
    """
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query % hotel_id)
    reviews = cursor.fetchall()
    cursor.close()
    return reviews


def getLatestTenReviews(mysql, cursor):
    query = """ SELECT * 
                FROM        review r, 
                            hotel h
                WHERE       h.hotel_id = r.hotel_id
                ORDER BY    date_reviewed DESC
                LIMIT       10;    
    """
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query)
    reviews = cursor.fetchall()
    cursor.close()
    return reviews


def getListOfReservationHistory(mysql, cursor, cust_id):
    query = """ SELECT distinct ho.hotel_name , ho.hotel_id 
                FROM        hotel ho, 
                            res_history res, 
                            customer cust 
                WHERE       ho.hotel_id = res.hotel_id
                AND         cust.cust_id = res.cust_id 
                AND         cust.cust_id = %s
    """

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query % cust_id)
    history = cursor.fetchall()
    cursor.close()
    return history


def createReview(mysql, cursor, reviewData):
    query = """ INSERT INTO review (rev_comment, rev_rating, hotel_id, profile_id, date_reviewed) 
                VALUES (%s, %s, %s, %s, NOW())
    """
    # Check if account exists in DB
    cursor = mysql.connection.cursor(cursor)

    cursor.execute(
        query, (reviewData[0], reviewData[1], reviewData[2], reviewData[3]))

    mysql.connection.commit()
