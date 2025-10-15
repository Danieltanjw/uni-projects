import MySQLdb.cursors
from flask_mysqldb import MySQL
from flask import session


def getListOfUpcomingBooking(mysql, cursor, userID):
    query = """ SELECT ho.hotel_name, cust.cust_id, DATE_FORMAT(res.start_date, \"%%d %%M %%Y\") AS startDate, 
                    DATE_FORMAT(res.end_Date, \"%%d %%M %%Y\") AS endDate, 
                    DATE_FORMAT(res.start_date, \"%%h:%%i %%p\") AS startTime, 
                    DATE_FORMAT(res.start_date, \"%%h:%%i %%p\") AS endTime, 
                    datediff(res.end_date, res.start_date)AS nights, room.type, 
                    CONVERT(room.price, CHAR) AS price, CONVERT((room.price),CHAR) AS total, 
                    CONVERT((select(total*nights)),CHAR) AS totalPrice 
                FROM        room room, 
                            customer cust, 
                            reservation res, 
                            hotel ho, 
                            booking book 
                WHERE       ho.hotel_id = res.hotel_id 
                AND         cust.cust_id = res.cust_id 
                AND         room.room_id = book.room_id 
                AND         book.reservation_id = res.reservation_id 
                AND         cust.cust_id= %s
    """

    # Check if account exists in DB
    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query,
                   [userID])
    # Fetch result
    booking = cursor.fetchall()
    cursor.close()
    return booking


def retrieveBookingHistory(mysql, cursor, cust_id):
    query = """ SELECT DISTINCT(h.hotel_name),pax, cust.cust_id, rh.start_date, rh.end_date, 
                    CONVERT(rh.price, CHAR) as price, datediff(end_date, start_date) as nights 
                FROM        hotel h 
                INNER JOIN  res_history rh ON rh.hotel_id = h.hotel_id 
                INNER JOIN  customer cust ON cust.cust_id = rh.cust_id 
                WHERE       rh.cust_id = %s 
                ORDER BY    rh.start_date DESC LIMIT 10;
    """

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query % cust_id)
    bookingHistory = cursor.fetchall()
    cursor.close()
    return bookingHistory


def retrieveUserMostBookedHotels(mysql, cursor, cust_id):
    query = """ SELECT REGEXP_REPLACE(concat(SUBSTRING_INDEX(h.hotel_name,' ', 2)), '[^\-a-zA-Z0-9]', ' ') as hotel_name, 
                    CONVERT(count(rh.cust_id), CHAR) as hcount 
                FROM        res_history rh 
                INNER JOIN  hotel h ON rh.hotel_id = h.hotel_id 
                WHERE       rh.cust_id=%s 
                GROUP BY    rh.hotel_id 
                ORDER BY    hcount DESC LIMIT 5;
    """
    cursor5 = mysql.connection.cursor(cursor)
    cursor5.execute(query % cust_id)
    topBookedHotels = cursor5.fetchall()
    cursor5.close()
    return topBookedHotels


def retrieveRecentDurationOfStay(mysql, cursor, cust_id):
    query = """ SELECT DISTINCT datediff(curdate(), end_date), datediff(end_date, start_date) as datedifference, 
                    REGEXP_REPLACE(concat(SUBSTRING_INDEX(h.hotel_name,' ', 2)), '[^\-a-zA-Z0-9]', ' ') as hotel_name 
                FROM        res_history rh 
                INNER JOIN  hotel h ON rh.hotel_id = h.hotel_id 
                WHERE       cust_id = %s 
                ORDER BY    datediff(curdate(), end_date) LIMIT 5;
    """
    cursor5 = mysql.connection.cursor(cursor)
    cursor5.execute(query % cust_id)
    durationOfStay = cursor5.fetchall()
    cursor5.close()
    return durationOfStay


def retrieveRecentAmtSpent(mysql, cursor, cust_id):
    query = """ SELECT DISTINCT REGEXP_REPLACE(concat(SUBSTRING_INDEX(h.hotel_name,' ', 2)), '[^\-a-zA-Z0-9]', ' ') as hotel_name, 
                    round(sum(price),2) as price 
                FROM        res_history rh 
                INNER JOIN  hotel h ON rh.hotel_id = h.hotel_id 
                WHERE       cust_id = %s 
                GROUP BY    hotel_name 
                ORDER BY    price DESC LIMIT 5;
    """

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query % cust_id)
    recentAmtSpent = cursor.fetchall()
    cursor.close()
    return recentAmtSpent


def retrieveTop5HighestRatingHotels(mysql, cursor):
    query = """ SELECT DISTINCT COUNT(r.review_id) AS numberofreview, h.hotel_name, h.hotel_addr, h.hotel_image, 
                        h.hotel_contact, h.hotel_email, h.hotel_id, ROUND(AVG(r.rev_rating), 2) AS averagerating 
                FROM         hotel h 
                INNER JOIN   review r ON r.hotel_id = h.hotel_id 
                GROUP BY h.hotel_id  
                ORDER BY averagerating DESC LIMIT 5;
    """

    cursor = mysql.connection.cursor(cursor)
    cursor.execute(query)
    topratedhotels = cursor.fetchall()
    cursor.close()
    return topratedhotels
