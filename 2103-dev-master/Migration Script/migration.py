import mysql.connector as mysql
from pymongo import MongoClient
from bson.objectid import ObjectId


sql_db = mysql.connect(
    host = "rm-gs595dd89hu8175hl6o.mysql.singapore.rds.aliyuncs.com",
    user = "ict1902632tyr",
    password = "RYT2362091",
    database = "sql1902632tyr",
)
sql_cursor = sql_db.cursor(dictionary=True)

mongo_client = MongoClient('mongodb+srv://Ray:raynoldtan@2103project.0au04.mongodb.net/2103?retryWrites=true&w=majority')
mongo_db = mongo_client['2103']

sql_cursor.execute("""  SELECT  *
                        FROM    amenities   """)

amenities = sql_cursor.fetchall()

mongo_db['amenities'].insert_many(amenities)

sql_cursor.execute("""  SELECT  *
                        FROM    hotel   """)

hotels = sql_cursor.fetchall()

for hotel in hotels:
    sql_cursor.execute(f""" SELECT  *
                            FROM    room
                            WHERE   hotel_id = {hotel['hotel_id']}  """)

    rooms = sql_cursor.fetchall()

    for room in rooms:
        sql_cursor.execute(f""" SELECT  GROUP_CONCAT(amen_id) AS ids
                                FROM    hotel_amen
                                WHERE   hotel_id = {room['hotel_id']}
                                        AND type = '{room['type']}'   """)

        results = sql_cursor.fetchone()
        amen_ids = results['ids'].split(',')
        room['amenity_ids'] = [mongo_db.amenities.find_one({"amenity_id" : int(id)})['_id'] for id in amen_ids]
        room['price'] = float(room['price'])
        room['_id'] = ObjectId()
        del room['hotel_id']

    hotel['rooms'] = rooms

mongo_db['hotels'].insert_many(hotels)

sql_cursor.execute("""  SELECT  *
                        FROM    customer    """)

customers = sql_cursor.fetchall()

for customer in customers:
    sql_cursor.execute(f""" SELECT  *
                            FROM    profile
                            WHERE   profile_id = {customer['profile_id']}   """)

    profile = sql_cursor.fetchone()
    profile['dob'] = profile['dob'].strftime("%Y-%m-%d")
    profile['_id'] = ObjectId()
    customer['profile'] = profile
    del customer['profile_id']

    sql_cursor.execute(f""" SELECT  *
                            FROM    review
                            WHERE   profile_id = {profile['profile_id']}    """)

    reviews = sql_cursor.fetchall()

    for review in reviews:
        review['_id'] = ObjectId()
        review['hotel_id'] = mongo_db.hotels.find_one({"hotel_id" : int(review['hotel_id'])})['_id']
        review['date_reviewed'] = review['date_reviewed'].strftime("%Y-%m-%d, %H:%M:%S")
        review['rev_rating'] = float(review['rev_rating'])
        del review['profile_id']

    customer['reviews'] = reviews

    sql_cursor.execute(f""" SELECT  *
                            FROM    reservation
                            WHERE   cust_id = {customer['cust_id']} """)

    reservations = sql_cursor.fetchall()

    for reservation in reservations:
        sql_cursor.execute(f""" SELECT  GROUP_CONCAT(room_id) AS ids
                                FROM    booking
                                WHERE   reservation_id = {reservation['reservation_id']}    """)

        results = sql_cursor.fetchone()
        room_ids = [] if results['ids'] == None else results['ids'].split(',')
        reservation['room_ids'] = []

        for id in room_ids:
            reservation['room_ids'].append(mongo_db.hotels.find_one({"rooms.room_id": int(id)},
                                                                    {"rooms.$._id": 1})['rooms'][0]['_id'])

        reservation['price'] = float(reservation['price'])
        reservation['reservation_date'] = reservation['reservation_date'].strftime("%Y-%m-%d, %H:%M:%S")
        reservation['start_date'] = reservation['start_date'].strftime("%Y-%m-%d, %H:%M:%S")
        reservation['end_date'] = reservation['end_date'].strftime("%Y-%m-%d, %H:%M:%S")
        reservation['hotel_id'] = mongo_db.hotels.find_one({"hotel_id": int(reservation['hotel_id'])})['_id']
        reservation['_id'] = ObjectId()
        del reservation['cust_id']

    customer['reservations'] = reservations

    sql_cursor.execute(f""" SELECT  *
                            FROM    res_history
                            WHERE   cust_id = {customer['cust_id']} """)

    res_history = sql_cursor.fetchall()

    for res in res_history:
        res['reservation_date'] = res['reservation_date'].strftime("%Y-%m-%d, %H:%M:%S")
        res['start_date'] = res['start_date'].strftime("%Y-%m-%d, %H:%M:%S")
        res['end_date'] = res['end_date'].strftime("%Y-%m-%d, %H:%M:%S")
        res['price'] = float(res['price'])
        res['hotel_id'] = mongo_db.hotels.find_one({"hotel_id": int(res['hotel_id'])})['_id']
        res['_id'] = ObjectId()
        res['reservation_id'] = ObjectId()
        del res['cust_id']

    customer['res_history'] = res_history

mongo_db['customers'].insert_many(customers)

mongo_db.amenities.update_many({}, {"$unset" : {"amenity_id" : ""}})
mongo_db.hotels.update_many({}, {"$unset" : {"hotel_id" : ""}})
mongo_db.hotels.update_many({}, {"$unset" : {"rooms.$[].room_id" : ""}})
mongo_db.customers.update_many({}, {"$unset" : {"cust_id" : ""}})
mongo_db.customers.update_many({}, {"$unset" : {"profile.profile_id" : ""}})
mongo_db.customers.update_many({}, {"$unset" : {"reviews.$[].review_id" : ""}})
mongo_db.customers.update_many({}, {"$unset" : {"reservations.$[].reservation_id" : ""}})
mongo_db.customers.update_many({}, {"$unset" : {"res_history.$[].history_id" : ""}})